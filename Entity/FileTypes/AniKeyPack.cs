// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.FileTypes.AniKeyPack
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using RYL_Model_Converter.Entity.Animation;
using RYL_Model_Converter.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

#nullable disable
namespace RYL_Model_Converter.Entity.FileTypes
{
  internal class AniKeyPack
  {
    public static short GetPackGroup(string path)
    {
      if (!File.Exists(path))
        return -1;
      using (FileStream input = new FileStream(path, FileMode.Open))
        return new BinaryReader((Stream) input).ReadInt16();
    }

    public static AniControllerPack Load(string filename)
    {
      using (MemoryStream input = new MemoryStream(File.ReadAllBytes(filename)))
      {
        BinaryReader br = new BinaryReader((Stream) input);
        AniControllerPack aniControllerPack = new AniControllerPack();
        aniControllerPack.Id = (int) br.ReadInt16();
        short num1 = br.ReadInt16();
        aniControllerPack.FrameCount = (int) br.ReadInt16();
        for (int bone = 0; bone < (int) num1; ++bone)
        {
          AniController cnt = new AniController();
          aniControllerPack.AddController(cnt, bone);
          short num2 = br.ReadInt16();
          short num3 = br.ReadInt16();
          for (int index = 0; index < (int) num2; ++index)
            cnt.Positions.Add(new AniPosKey()
            {
              Tick = br.ReadInt16(),
              Crap = br.ReadInt16(),
              Pos = br.ReadVector3()
            });
          for (int index = 0; index < (int) num3; ++index)
            cnt.Rotations.Add(new AniRotKey()
            {
              Tick = br.ReadInt16(),
              Crap = br.ReadInt16(),
              Rot = br.ReadQuaternion()
            });
        }
        return aniControllerPack;
      }
    }

    public static void Save(AniControllerPack pack, string filename)
    {
      using (MemoryStream output = new MemoryStream())
      {
        BinaryWriter bw = new BinaryWriter((Stream) output);
        bw.Write((short) pack.Id);
        bw.Write((short) pack.Controllers.Count);
        bw.Write((short) pack.FrameCount);
        if (pack.Controllers.Count > 0)
        {
          IEnumerable<KeyValuePair<int, AniController>> source = (IEnumerable<KeyValuePair<int, AniController>>) pack.Controllers.OrderBy<KeyValuePair<int, AniController>, int>((Func<KeyValuePair<int, AniController>, int>) (kv => kv.Key));
          int key = source.Last<KeyValuePair<int, AniController>>().Key;
          for (int nC = 0; nC <= key; nC++)
          {
            if (source.Any<KeyValuePair<int, AniController>>((Func<KeyValuePair<int, AniController>, bool>) (x => x.Key == nC)))
            {
              AniController controller = pack.GetController(nC);
              bw.Write((short) controller.Positions.Count);
              bw.Write((short) controller.Rotations.Count);
              foreach (AniPosKey position in controller.Positions)
              {
                bw.Write((int) position.Tick);
                bw.Write(position.Pos);
              }
              foreach (AniRotKey rotation in controller.Rotations)
              {
                bw.Write((int) rotation.Tick);
                bw.Write(rotation.Rot);
              }
            }
          }
        }
        File.WriteAllBytes(filename, output.ToArray());
      }
    }
  }
}
