// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.FileTypes.SkeletonKeyData
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;
using RYL_Model_Converter.Entity.Animation;
using RYL_Model_Converter.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

#nullable disable
namespace RYL_Model_Converter.Entity.FileTypes
{
  internal class SkeletonKeyData
  {
    public static SkeletonPart Load(string fileName, byte[] cryptoKey)
    {
      byte[] numArray = File.ReadAllBytes(fileName);
      if (cryptoKey != null && cryptoKey.Length != 0)
        Xors.Xor(numArray, cryptoKey);
      using (MemoryStream memoryStream = new MemoryStream(numArray))
      {
        string[] strArray = new StreamReader((Stream) memoryStream).ReadToEnd().Split(new string[3]
        {
          "\r\n",
          "\r",
          "\n"
        }, StringSplitOptions.None);
        bool flag1 = false;
        bool flag2 = false;
        SkeletonPart skeletonPart = (SkeletonPart) null;
        SkeletonPart skele = new SkeletonPart();
        int num1 = 0;
        Dictionary<SkeletonPart, int> source = new Dictionary<SkeletonPart, int>();
        KeyValuePair<SkeletonPart, int> keyValuePair1;
        foreach (string str1 in strArray)
        {
          string str2 = str1.Trim();
          if (!(str2 == "") && !str2.StartsWith("//"))
          {
            string[] splits = str2.Split(new string[2]
            {
              " ",
              "\t"
            }, StringSplitOptions.RemoveEmptyEntries);
            if (splits[0].ToLower() == "skeleton")
              flag1 = true;
            else if (splits[0].ToLower() == "tminverse")
              flag2 = true;
            else if (splits[0] == ";")
            {
              flag2 = false;
              flag1 = false;
            }
            else if (flag1)
            {
              int num2 = int.Parse(splits[1]);
              SkeletonPart key = num2 != -1 ? new SkeletonPart() : skele;
              source.Add(key, num2);
              key.Id = int.Parse(splits[0]);
              key.SkeletonGroup = int.Parse(splits[2]);
              key.RelativeId = int.Parse(splits[3]);
              key.Name = str2.Substring(str2.IndexOf('"') + 1, str2.Length - str2.IndexOf('"') - 2);
            }
            else if (flag2)
            {
              if (splits[0].ToLower() == "matrix")
              {
                num1 = 1;
                keyValuePair1 = source.Single<KeyValuePair<SkeletonPart, int>>((Func<KeyValuePair<SkeletonPart, int>, bool>) (x => x.Key.Id == int.Parse(splits[1])));
                skeletonPart = keyValuePair1.Key;
              }
              else if (num1 > 0)
              {
                switch (num1)
                {
                  case 1:
                    skeletonPart.World.M11 = float.Parse(splits[0], (IFormatProvider) Program.NumberFormat);
                    skeletonPart.World.M12 = float.Parse(splits[1], (IFormatProvider) Program.NumberFormat);
                    skeletonPart.World.M13 = float.Parse(splits[2], (IFormatProvider) Program.NumberFormat);
                    skeletonPart.World.M14 = 0.0f;
                    break;
                  case 2:
                    skeletonPart.World.M21 = float.Parse(splits[0], (IFormatProvider) Program.NumberFormat);
                    skeletonPart.World.M22 = float.Parse(splits[1], (IFormatProvider) Program.NumberFormat);
                    skeletonPart.World.M23 = float.Parse(splits[2], (IFormatProvider) Program.NumberFormat);
                    skeletonPart.World.M24 = 0.0f;
                    break;
                  case 3:
                    skeletonPart.World.M31 = float.Parse(splits[0], (IFormatProvider) Program.NumberFormat);
                    skeletonPart.World.M32 = float.Parse(splits[1], (IFormatProvider) Program.NumberFormat);
                    skeletonPart.World.M33 = float.Parse(splits[2], (IFormatProvider) Program.NumberFormat);
                    skeletonPart.World.M34 = 0.0f;
                    break;
                  case 4:
                    skeletonPart.World.M41 = float.Parse(splits[0], (IFormatProvider) Program.NumberFormat);
                    skeletonPart.World.M42 = float.Parse(splits[1], (IFormatProvider) Program.NumberFormat);
                    skeletonPart.World.M43 = float.Parse(splits[2], (IFormatProvider) Program.NumberFormat);
                    skeletonPart.World.M44 = 1f;
                    num1 = -1;
                    break;
                }
                ++num1;
              }
            }
          }
        }
        foreach (KeyValuePair<SkeletonPart, int> keyValuePair2 in source)
        {
          KeyValuePair<SkeletonPart, int> kv = keyValuePair2;
          if (kv.Value != -1)
          {
            keyValuePair1 = source.Single<KeyValuePair<SkeletonPart, int>>((Func<KeyValuePair<SkeletonPart, int>, bool>) (x => x.Key.Id == kv.Value));
            SkeletonPart key = keyValuePair1.Key;
            key.SkeletonParts.Add(kv.Key);
            kv.Key.Parent = key;
          }
        }
        SkeletonKeyData.AbsoluteToRelativeWorlds(skele, new Matrix?());
        skele.SetBonePositions();
        return skele;
      }
    }

    private static void AbsoluteToRelativeWorlds(SkeletonPart skele, Matrix? parent)
    {
      skele.World = Matrix.Invert(skele.World);
      Matrix world = skele.World;
      if (parent.HasValue)
        skele.World *= Matrix.Invert(parent.Value);
      skele.OrigWorld = skele.World;
      foreach (SkeletonPart skeletonPart in skele.SkeletonParts)
        SkeletonKeyData.AbsoluteToRelativeWorlds(skeletonPart, new Matrix?(world));
    }

    public static void Save(SkeletonPart skeleton, string fileName, byte[] cryptoKey)
    {
      using (MemoryStream memoryStream = new MemoryStream())
      {
        StreamWriter streamWriter = new StreamWriter((Stream) memoryStream);
        IEnumerable<SkeletonPart> source = (IEnumerable<SkeletonPart>) skeleton.UnNest<SkeletonPart>((Func<SkeletonPart, IEnumerable<SkeletonPart>>) (s => (IEnumerable<SkeletonPart>) s.SkeletonParts)).OrderBy<SkeletonPart, int>((Func<SkeletonPart, int>) (x => x.RelativeId)).OrderByDescending<SkeletonPart, int>((Func<SkeletonPart, int>) (x => x.SkeletonGroup));
        streamWriter.WriteLine("SKELETON_KEY_DATA");
        streamWriter.WriteLine();
        streamWriter.WriteLine("skeletoncount {0}", (object) source.Count<SkeletonPart>());
        streamWriter.WriteLine();
        streamWriter.WriteLine(nameof (skeleton));
        int num1 = 0;
        foreach (SkeletonPart skeletonPart in source)
          streamWriter.WriteLine("\t{0}\t{1}\t{2}\t{3}\t\"{4}\"", (object) (skeletonPart.Id = num1++), (object) (skeletonPart.Parent != null ? skeletonPart.Parent.Id : -1), (object) skeletonPart.SkeletonGroup, (object) skeletonPart.RelativeId, (object) skeletonPart.Name);
        streamWriter.WriteLine(";");
        streamWriter.WriteLine();
        streamWriter.WriteLine("aniholdercount " + source.Select<SkeletonPart, int>((Func<SkeletonPart, int>) (x => x.SkeletonGroup)).Distinct<int>().Count<int>().ToString());
        streamWriter.WriteLine();
        streamWriter.WriteLine("TMinverse");
        int num2 = 0;
        foreach (SkeletonPart skeletonPart in source)
        {
          streamWriter.WriteLine("\tmatrix {0}", (object) skeletonPart.Id);
          Matrix matrix = Matrix.Invert(skeletonPart.GetAbsoluteWorld());
          streamWriter.WriteLine("\t\t{0} {1} {2}", (object) SkeletonKeyData.Stringify(matrix.M11), (object) SkeletonKeyData.Stringify(matrix.M12), (object) SkeletonKeyData.Stringify(matrix.M13));
          streamWriter.WriteLine("\t\t{0} {1} {2}", (object) SkeletonKeyData.Stringify(matrix.M21), (object) SkeletonKeyData.Stringify(matrix.M22), (object) SkeletonKeyData.Stringify(matrix.M23));
          streamWriter.WriteLine("\t\t{0} {1} {2}", (object) SkeletonKeyData.Stringify(matrix.M31), (object) SkeletonKeyData.Stringify(matrix.M32), (object) SkeletonKeyData.Stringify(matrix.M33));
          streamWriter.WriteLine("\t\t{0} {1} {2}", (object) SkeletonKeyData.Stringify(matrix.M41), (object) SkeletonKeyData.Stringify(matrix.M42), (object) SkeletonKeyData.Stringify(matrix.M43));
          if (num2 != source.Count<SkeletonPart>() - 1)
            streamWriter.WriteLine();
          ++num2;
        }
        streamWriter.WriteLine(";");
        streamWriter.WriteLine();
        streamWriter.Flush();
        byte[] array = memoryStream.ToArray();
        if (cryptoKey != null && cryptoKey.Length != 0)
          Xors.Xor(array, cryptoKey);
        File.WriteAllBytes(fileName, array);
      }
    }

    private static string Stringify(float obj)
    {
      return string.Format((IFormatProvider) Program.NumberFormat, "{0:0.000000}", (object) obj);
    }
  }
}
