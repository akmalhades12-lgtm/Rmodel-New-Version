// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.FileTypes.GCMDS
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;
using RYL_Model_Converter.Util;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

#nullable disable
namespace RYL_Model_Converter.Entity.FileTypes
{
  public class GCMDS
  {
    public string SkeletonKey;
    public int MeshType;
    public Dictionary<string, int> SkeletonParts = new Dictionary<string, int>();
    public Dictionary<string, int> OutfitSlots = new Dictionary<string, int>();
    public List<string> AttachmentSlots = new List<string>();
    public List<string> StaticSlots = new List<string>();
    public List<AttachmentSet> AttachmentSets = new List<AttachmentSet>();
    public List<MotionSheet> MotionSheets = new List<MotionSheet>();
    public List<OutfitSet> OutfitSets = new List<OutfitSet>();
    public string DefaultOutfit;
    public MotionSheet DefaultMotionSheet;
    public MSMotion DefaultMotion;
    public bool? AlphaUsed;
    public int? NameTagBias;
    public List<string> Effects = new List<string>();
    public float? DefaultScale;
    public List<ShaderInfo> Shaders = new List<ShaderInfo>();
    public List<BoundingCylinder> BoundingCylinders = new List<BoundingCylinder>();
    public Dictionary<string, AttachmentSet> DefaultAttachmentSets = new Dictionary<string, AttachmentSet>();

    public string FileName { get; set; }

    public byte[] CryptoKey { get; set; }

    public GCMDS()
    {
      this.SkeletonParts.Add("BODY", 0);
      this.SkeletonParts.Add("HEAD", 0);
      this.MeshType = 1;
      this.OutfitSlots.Add("BODY", 1);
    }

    public GCMDS(string fileName) => this.Load(fileName);

    public GCMDS(string fileName, byte[] crypto)
    {
      this.CryptoKey = crypto;
      this.Load(fileName);
    }

    private float[] ReadFloatArray(string line, bool skipLastLetter = true)
    {
      if (line.EndsWith("A"))
        line = line.Substring(0, line.Length - 1);
      List<float> floatList = new List<float>();
      string str1 = line;
      string[] separator = new string[3]{ " ", "\t", "," };
      foreach (string str2 in str1.Split(separator, StringSplitOptions.RemoveEmptyEntries))
      {
        string s = skipLastLetter ? str2.Substring(0, str2.Length - 1) : str2;
        floatList.Add(float.Parse(s, (IFormatProvider) CultureInfo.InvariantCulture.NumberFormat));
      }
      return floatList.ToArray();
    }

    public void Load(string fileName)
    {
      this.FileName = fileName;
      byte[] numArray = File.ReadAllBytes(fileName);
      if (this.CryptoKey != null && this.CryptoKey.Length != 0)
        Xors.Xor(numArray, this.CryptoKey);
      using (MemoryStream memoryStream = new MemoryStream(numArray))
      {
        string[] strArray = new StreamReader((Stream) memoryStream).ReadToEnd().Split(new string[3]
        {
          "\r\n",
          "\r",
          "\n"
        }, StringSplitOptions.None);
        bool flag1 = false;
        bool readMotionSheets = false;
        bool flag2 = false;
        bool readOutfitSets = false;
        OutfitSet readingSet = (OutfitSet) null;
        MotionSheet readingSheet = (MotionSheet) null;
        MSMotion readingMotion = (MSMotion) null;
        bool flag3 = false;
        bool flag4 = false;
        bool readAttachmentSets = false;
        bool flag5 = false;
        AttachmentSet readingAttachmentSet = (AttachmentSet) null;
        AttachmentHolder readingAttachmentHolder = (AttachmentHolder) null;
        bool flag6 = false;
        bool flag7 = false;
        bool flag8 = false;
        int num = 0;
        foreach (string str in strArray)
        {
          ++num;
          try
          {
            string line = str.Trim();
            if (!(line == "") && !line.StartsWith("//"))
            {
              if (line.Contains("//"))
                line = line.Substring(0, line.IndexOf("//")).Trim();
              string[] splits = line.Split(new string[2]
              {
                " ",
                "\t"
              }, StringSplitOptions.RemoveEmptyEntries);
              if (flag5)
              {
                if (this.Read_default_attachment(ref line, splits))
                  flag5 = false;
              }
              else if (readAttachmentSets && readingAttachmentSet != null && readingAttachmentHolder != null)
                readingAttachmentHolder = this.Read_attachmentset_content_holder(readingAttachmentHolder, line, splits);
              else if (readAttachmentSets && readingAttachmentSet != null)
                GCMDS.Read_attachmentset_content(ref readingAttachmentSet, ref readingAttachmentHolder, ref line, splits);
              else if (readAttachmentSets)
                this.Read_attachmentset(ref readAttachmentSets, ref readingAttachmentSet, ref line, splits);
              else if (flag1)
              {
                if (this.Read_skelpart(splits))
                  flag1 = false;
              }
              else if (readMotionSheets)
                this.Read_motionsheet(ref readMotionSheets, ref readingSheet, ref readingMotion, ref line, ref splits);
              else if (flag2)
              {
                if (this.Read_outfitslot(splits))
                  flag2 = false;
              }
              else if (readOutfitSets && readingSet != null)
                GCMDS.Read_outfitset_content(ref readingSet, ref line, ref splits);
              else if (readOutfitSets)
                this.Read_outfitset(ref readOutfitSets, ref readingSet, ref line, ref splits);
              else if (flag3)
              {
                if (this.Read_effectinfo(line))
                  flag3 = false;
              }
              else if (flag4)
              {
                if (this.Read_attachmentslot(line))
                  flag4 = false;
              }
              else if (flag6)
              {
                if (this.Read_staticslot(line))
                  flag6 = false;
              }
              else if (flag7)
              {
                if (this.Read_shaderinfo(line))
                  flag7 = false;
              }
              else if (flag8)
              {
                if (this.Read_boundingcylinder(line))
                  flag8 = false;
              }
              else if (splits[0] == "skey")
                this.Cmd_skey(line, splits);
              else if (splits[0] == "meshtype")
                this.Cmd_meshtype(splits);
              else if (splits[0] == "skelpart")
                flag1 = true;
              else if (splits[0] == "motionsheet")
                readMotionSheets = true;
              else if (splits[0] == "outfitslot")
                flag2 = true;
              else if (splits[0] == "staticslot")
                flag6 = true;
              else if (splits[0] == "outfitset")
                readOutfitSets = true;
              else if (splits[0] == "default_outfit")
                this.Cmd_default_outfit(line, splits);
              else if (splits[0] == "default_motion")
                this.Cmd_default_motion(splits);
              else if (splits[0] == "alpha_used")
                this.Cmd_alpha_used(splits);
              else if (splits[0] == "nametag_bias")
                this.Cmd_nametag_bias(splits);
              else if (splits[0] == "effectinfo")
                flag3 = true;
              else if (splits[0] == "default_scale")
                this.Cmd_default_scale(splits);
              else if (splits[0] == "attachmentslot")
                flag4 = true;
              else if (splits[0] == "attachmentset")
                readAttachmentSets = true;
              else if (splits[0] == "default_attachment")
                flag5 = true;
              else if (splits[0] == "shaderinfo")
              {
                flag7 = true;
              }
              else
              {
                if (!(splits[0] == "boundingcylinder"))
                  throw new Exception("Unknown tag in gcmds. Crypto key is correct?");
                flag8 = true;
              }
            }
          }
          catch (Exception ex)
          {
            throw new Exception(string.Format("The line {0}:\"{1}\" is invalid", (object) num, (object) str), ex);
          }
        }
      }
    }

    private bool Read_default_attachment(ref string line, string[] splits)
    {
      bool flag = line.Contains(";");
      if (flag)
        line = line.Substring(0, line.IndexOf(';')).Trim();
      if (line != "")
      {
        string setname;
        if (splits[1].StartsWith("\""))
        {
          line = line.Substring(splits[0].Length).Trim().Substring(1);
          setname = line.Substring(0, line.IndexOf("\""));
        }
        else
          setname = splits[1];
        this.DefaultAttachmentSets.Add(splits[0], this.AttachmentSets.Single<AttachmentSet>((Func<AttachmentSet, bool>) (x => x.Name == setname)));
      }
      return flag;
    }

    private AttachmentHolder Read_attachmentset_content_holder(
      AttachmentHolder readingAttachmentHolder,
      string line,
      string[] splits)
    {
      if (splits[0] == ";")
        readingAttachmentHolder = (AttachmentHolder) null;
      else if (splits[0] == "skel")
        readingAttachmentHolder.Skeleton = splits[1];
      else if (splits[0] == "pos")
      {
        float[] numArray = this.ReadFloatArray(line.Substring(splits[0].Length).Trim());
        readingAttachmentHolder.Position = new Vector3(numArray[0], numArray[1], numArray[2]);
      }
      else if (splits[0] == "rot")
      {
        float[] numArray = this.ReadFloatArray(line.Substring(splits[0].Length).Trim());
        readingAttachmentHolder.Rotation = new Quaternion(numArray[0], numArray[1], numArray[2], numArray[3]);
      }
      return readingAttachmentHolder;
    }

    private static void Read_attachmentset_content(
      ref AttachmentSet readingAttachmentSet,
      ref AttachmentHolder readingAttachmentHolder,
      ref string line,
      string[] splits)
    {
      if (splits[0] == ";")
        readingAttachmentSet = (AttachmentSet) null;
      else if (splits[0] == "type")
        readingAttachmentSet.Type = int.Parse(splits[1]);
      else if (splits[0] == "mesh")
      {
        if (splits[1].StartsWith("\""))
        {
          line = line.Substring(splits[0].Length).Trim().Substring(1);
          readingAttachmentSet.Mesh = line.Substring(0, line.IndexOf("\""));
        }
        else
          readingAttachmentSet.Mesh = splits[1];
      }
      else if (splits[0] == "tex")
      {
        bool flag = splits[1].StartsWith("\"");
        if (flag)
        {
          line = line.Substring(splits[0].Length).Trim();
          readingAttachmentSet.Texture = line.Substring(1, line.IndexOf("\"", 1) - 1);
        }
        else
          readingAttachmentSet.Texture = splits[1];
        line = line.Substring(readingAttachmentSet.Texture.Length + (flag ? 2 : 0)).Trim();
        if (!line.StartsWith(":"))
          return;
        line = line.Substring(1).Trim();
        readingAttachmentSet.BumpTexture = !line.StartsWith("\"") ? line : line.Substring(1, line.IndexOf("\"", 1) - 1);
      }
      else
      {
        if (!(splits[0] == "holder"))
          return;
        readingAttachmentHolder = new AttachmentHolder();
        readingAttachmentSet.Holders.Add(readingAttachmentHolder);
      }
    }

    private void Read_attachmentset(
      ref bool readAttachmentSets,
      ref AttachmentSet readingAttachmentSet,
      ref string line,
      string[] splits)
    {
      if (splits[0] == ";")
      {
        readAttachmentSets = false;
      }
      else
      {
        if (!(splits[0] == "set"))
          return;
        readingAttachmentSet = new AttachmentSet();
        if (splits[1].StartsWith("\""))
        {
          line = line.Substring(splits[0].Length).Trim().Substring(1);
          readingAttachmentSet.Name = line.Substring(0, line.IndexOf("\""));
        }
        else
          readingAttachmentSet.Name = splits[1];
        this.AttachmentSets.Add(readingAttachmentSet);
      }
    }

    private bool Read_skelpart(string[] splits)
    {
      if (splits[0] == ";")
        return true;
      this.SkeletonParts.Add(splits[0], int.Parse(splits[1]));
      return false;
    }

    private void Read_motionsheet(
      ref bool readMotionSheets,
      ref MotionSheet readingSheet,
      ref MSMotion readingMotion,
      ref string line,
      ref string[] splits)
    {
      if (splits[0] == ";" && readingMotion == null)
      {
        if (readingSheet != null)
        {
          if (readingSheet.Parent != null)
            readingSheet = readingSheet.Parent;
          else
            readingSheet = (MotionSheet) null;
        }
        else
          readMotionSheets = false;
      }
      else if (splits[0] == "sheet")
      {
        MotionSheet motionSheet = new MotionSheet()
        {
          Name = splits[1].Replace("\"", "")
        };
        if (readingSheet != null)
        {
          motionSheet.Parent = readingSheet;
          readingSheet.SubSheets.Add(motionSheet);
        }
        else
          this.MotionSheets.Add(motionSheet);
        readingSheet = motionSheet;
      }
      else
      {
        if (readingSheet == null)
          return;
        bool flag = false;
        if (readingMotion == null)
        {
          readingMotion = new MSMotion()
          {
            Name = splits[0]
          };
          readingSheet.Motions.Add(readingMotion);
          line = line.Substring(readingMotion.Name.Length).Trim();
        }
        if (line.Contains<char>(';'))
        {
          flag = true;
          line = line.Substring(0, line.IndexOf(';'));
        }
        if (line != "")
        {
          splits = line.Split(new string[2]{ " ", "\t" }, StringSplitOptions.RemoveEmptyEntries);
          int result = -1;
          if (splits.Length > 1 && int.TryParse(splits[splits.Length - 1], out result))
            Array.Resize<string>(ref splits, splits.Length - 1);
          readingMotion.Animations.Add(new MSAnimation()
          {
            Files = ((IEnumerable<string>) splits).ToList<string>(),
            Chance = result
          });
        }
        if (flag)
          readingMotion = (MSMotion) null;
      }
    }

    private bool Read_outfitslot(string[] splits)
    {
      if (splits[0] == ";")
        return true;
      this.OutfitSlots.Add(splits[0], int.Parse(splits[1]));
      return false;
    }

    private static void Read_outfitset_content(
      ref OutfitSet readingSet,
      ref string line,
      ref string[] splits)
    {
      if (splits[0] == ";")
      {
        readingSet = (OutfitSet) null;
      }
      else
      {
        bool flag1 = line.EndsWith(";");
        if (flag1)
          line = line.Substring(0, line.IndexOf(';'));
        string str1 = splits[0];
        bool flag2 = str1.StartsWith("\"");
        if (flag2)
        {
          string str2 = line.Substring(1);
          str1 = str2.Substring(0, str2.IndexOf('"'));
        }
        line = line.Substring(str1.Length + (flag2 ? 2 : 0)).Trim();
        splits = line.Split(new string[2]{ " ", "\t" }, StringSplitOptions.RemoveEmptyEntries);
        string str3 = splits[0];
        bool flag3 = str3.StartsWith("\"");
        if (flag3)
        {
          string str4 = str3.Substring(1);
          str3 = str4.Substring(0, str4.IndexOf('"'));
        }
        line = line.Substring(str3.Length + (flag3 ? 2 : 0)).Trim();
        string str5 = (string) null;
        if (line.StartsWith(":"))
        {
          line = line.Substring(1).Trim();
          splits = line.Split(new string[2]{ " ", "\t" }, StringSplitOptions.RemoveEmptyEntries);
          str5 = splits[0];
          if (str5.StartsWith("\""))
          {
            string str6 = str5.Substring(1);
            str5 = str6.Substring(0, str6.IndexOf('"'));
          }
        }
        if (str1 == "NULL")
          str1 = (string) null;
        if (str3 == "NULL")
          str3 = (string) null;
        if (str5 == "NULL")
          str5 = (string) null;
        readingSet.Items.Add(new OutfitSetItem()
        {
          Texture = str3,
          Mesh = str1,
          BumpTexture = str5
        });
        if (flag1)
          readingSet = (OutfitSet) null;
      }
    }

    private void Read_outfitset(
      ref bool readOutfitSets,
      ref OutfitSet readingSet,
      ref string line,
      ref string[] splits)
    {
      if (splits[0] == ";")
      {
        readOutfitSets = false;
      }
      else
      {
        if (!(splits[0] == "set"))
          return;
        readingSet = new OutfitSet();
        this.OutfitSets.Add(readingSet);
        bool flag1 = splits[1].StartsWith("\"");
        if (flag1)
        {
          string str = line.Substring(splits[0].Length).Trim();
          readingSet.Name = str.Substring(1, str.IndexOf('"', 1) - 1);
        }
        else
          readingSet.Name = splits[1];
        line = line.Substring("set ".Length + readingSet.Name.Length + (flag1 ? 2 : 0)).Trim();
        splits = line.Split(new string[2]{ " ", "\t" }, StringSplitOptions.RemoveEmptyEntries);
        if (splits.Length > 1 && splits[0] == "link")
        {
          bool flag2 = splits[1].StartsWith("\"");
          if (flag2)
          {
            string str = line.Substring(splits[0].Length).Trim();
            readingSet.LinkedSet = str.Substring(1, str.IndexOf('"', 1) - 1);
          }
          else
            readingSet.LinkedSet = splits[1];
          line = line.Substring("link ".Length + readingSet.LinkedSet.Length + (flag2 ? 2 : 0)).Trim();
          splits = line.Split(new string[2]{ " ", "\t" }, StringSplitOptions.RemoveEmptyEntries);
          readingSet.LinkedSlot = splits[0];
        }
      }
    }

    private bool Read_effectinfo(string line)
    {
      bool flag = line.Contains(";");
      if (flag)
        line = line.Substring(0, line.IndexOf(';')).Trim();
      while (line != "")
      {
        string str;
        if (line.StartsWith("\""))
        {
          line = line.Substring(1);
          str = line.Substring(0, line.IndexOf("\""));
          line = line.Substring(str.Length + 1).Trim();
        }
        else
        {
          str = line.Split(new string[2]{ " ", "\t" }, StringSplitOptions.RemoveEmptyEntries)[0];
          line = line.Substring(str.Length).Trim();
        }
        this.Effects.Add(str);
      }
      return flag;
    }

    private void Cmd_meshtype(string[] splits) => this.MeshType = int.Parse(splits[1]);

    private void Cmd_default_scale(string[] splits)
    {
      this.DefaultScale = new float?(float.Parse(splits[1].Replace("f", ""), (IFormatProvider) CultureInfo.InvariantCulture.NumberFormat));
    }

    private void Cmd_alpha_used(string[] splits)
    {
      this.AlphaUsed = new bool?(bool.Parse(splits[1]));
    }

    private void Cmd_nametag_bias(string[] splits)
    {
      this.NameTagBias = new int?(int.Parse(splits[1]));
    }

    private bool Read_attachmentslot(string line)
    {
      bool flag = line.Contains(";");
      if (flag)
        line = line.Substring(0, line.IndexOf(';')).Trim();
      if (line != "")
      {
        string str1 = line;
        string[] separator = new string[2]{ " ", "\t" };
        foreach (string str2 in str1.Split(separator, StringSplitOptions.RemoveEmptyEntries))
          this.AttachmentSlots.Add(str2);
      }
      return flag;
    }

    private bool Read_staticslot(string line)
    {
      bool flag = line.Contains(";");
      if (flag)
        line = line.Substring(0, line.IndexOf(';')).Trim();
      if (line != "")
      {
        string str1 = line;
        string[] separator = new string[2]{ " ", "\t" };
        foreach (string str2 in str1.Split(separator, StringSplitOptions.RemoveEmptyEntries))
          this.StaticSlots.Add(str2);
      }
      return flag;
    }

    private bool Read_shaderinfo(string line)
    {
      bool flag = line.Contains(";");
      if (flag)
        line = line.Substring(0, line.IndexOf(';')).Trim();
      if (line != "")
      {
        string[] strArray1 = line.Split(new string[3]
        {
          " ",
          "\t",
          ","
        }, StringSplitOptions.RemoveEmptyEntries);
        ShaderInfo shaderInfo = new ShaderInfo();
        this.Shaders.Add(shaderInfo);
        shaderInfo.Shader = strArray1[0];
        shaderInfo.Type = int.Parse(strArray1[1]);
        line = line.Substring(shaderInfo.Shader.Length).Trim().Substring(shaderInfo.Type.ToString().Length).Trim();
        string[] strArray2 = line.Split(new string[2]
        {
          " ",
          "\t"
        }, StringSplitOptions.RemoveEmptyEntries);
        shaderInfo.Options = !strArray2[0].StartsWith("\"") ? strArray2[0] : line.Substring(1, line.IndexOf('"', 1) - 1);
      }
      return flag;
    }

    private bool Read_boundingcylinder(string line)
    {
      bool flag = line.Contains(";");
      if (flag)
        line = line.Substring(0, line.IndexOf(';')).Trim();
      if (line != "")
      {
        string[] strArray = line.Split(new string[3]
        {
          " ",
          "\t",
          ","
        }, StringSplitOptions.RemoveEmptyEntries);
        BoundingCylinder boundingCylinder = new BoundingCylinder();
        this.BoundingCylinders.Add(boundingCylinder);
        boundingCylinder.Bone_idx_bottom = int.Parse(strArray[0]);
        boundingCylinder.Bone_idx_top = int.Parse(strArray[1]);
        boundingCylinder.Radius_bottom = float.Parse(strArray[2].Replace("f", ""), (IFormatProvider) CultureInfo.InvariantCulture.NumberFormat);
        boundingCylinder.Radius_top = float.Parse(strArray[3].Replace("f", ""), (IFormatProvider) CultureInfo.InvariantCulture.NumberFormat);
      }
      return flag;
    }

    private void Cmd_skey(string line, string[] splits)
    {
      if (splits.Length > 1)
      {
        if (splits[1].StartsWith("\""))
        {
          string str = line.Substring(splits[0].Length).Trim().Substring(1);
          this.SkeletonKey = str.Substring(0, str.Length - 1);
        }
        else
          this.SkeletonKey = splits[1];
      }
      else
        this.SkeletonKey = (string) null;
    }

    private void Cmd_default_motion(string[] splits)
    {
      MotionSheet motionSheet = (MotionSheet) null;
      for (int index = 1; index < splits.Length - 1; ++index)
      {
        string s = splits[index];
        motionSheet = (motionSheet == null ? (IEnumerable<MotionSheet>) this.MotionSheets : (IEnumerable<MotionSheet>) motionSheet.SubSheets).Single<MotionSheet>((Func<MotionSheet, bool>) (x => x.Name == s));
      }
      this.DefaultMotionSheet = motionSheet;
      this.DefaultMotion = motionSheet.Motions.Single<MSMotion>((Func<MSMotion, bool>) (x => x.Name == splits[splits.Length - 1]));
    }

    private void Cmd_default_outfit(string line, string[] splits)
    {
      if (splits[1].StartsWith("\""))
      {
        string str = line.Substring(splits[0].Length).Trim().Substring(1);
        this.DefaultOutfit = str.Substring(0, str.Length - 1);
      }
      else
        this.DefaultOutfit = splits[1];
    }

    public void Save(byte[] crypto)
    {
      this.CryptoKey = crypto;
      this.Save();
    }

    private void Save()
    {
      if (string.IsNullOrEmpty(this.FileName))
        throw new Exception("Filename empty");
      using (MemoryStream memoryStream = new MemoryStream())
      {
        StreamWriter sw = new StreamWriter((Stream) memoryStream);
        sw.WriteLine("skey \"{0}\"", (object) this.SkeletonKey);
        sw.WriteLine();
        sw.WriteLine("meshtype {0}\t// 0 = TEXPIECE, 1 = TEXTURE", (object) this.MeshType);
        sw.WriteLine();
        if (this.SkeletonParts.Count > 0)
        {
          sw.WriteLine("skelpart");
          foreach (KeyValuePair<string, int> skeletonPart in this.SkeletonParts)
            sw.WriteLine("\t{0} {1}", (object) skeletonPart.Key, (object) skeletonPart.Value);
          sw.WriteLine(";");
          sw.WriteLine();
        }
        if (this.BoundingCylinders.Count > 0)
        {
          sw.WriteLine("boundingcylinder");
          foreach (BoundingCylinder boundingCylinder in this.BoundingCylinders)
            sw.WriteLine("\t{0}\t{1}\t{2}f\t{3}f", (object) boundingCylinder.Bone_idx_bottom, (object) boundingCylinder.Bone_idx_top, (object) GCMDS.Stringify(boundingCylinder.Radius_bottom), (object) GCMDS.Stringify(boundingCylinder.Radius_top));
          sw.WriteLine(";");
          sw.WriteLine();
        }
        if (this.MotionSheets.Count > 0)
        {
          sw.WriteLine("motionsheet");
          foreach (MotionSheet motionSheet in this.MotionSheets)
            this.WriteMotionSheet(sw, motionSheet, 1);
          sw.WriteLine(";");
          sw.WriteLine();
        }
        if (this.StaticSlots.Count > 0)
        {
          sw.WriteLine("staticslot");
          sw.WriteLine("\t{0};", (object) string.Join(" ", (IEnumerable<string>) this.StaticSlots));
          sw.WriteLine();
        }
        if (this.OutfitSlots.Count > 0)
        {
          sw.WriteLine("outfitslot");
          foreach (KeyValuePair<string, int> outfitSlot in this.OutfitSlots)
            sw.WriteLine("\t{0} {1}", (object) outfitSlot.Key, (object) outfitSlot.Value);
          sw.WriteLine(";");
          sw.WriteLine();
        }
        if (this.AttachmentSlots.Count > 0)
        {
          sw.WriteLine("attachmentslot");
          sw.WriteLine("\t{0};", (object) string.Join(" ", (IEnumerable<string>) this.AttachmentSlots));
          sw.WriteLine();
        }
        if (this.AttachmentSets.Count > 0)
        {
          sw.WriteLine("attachmentset");
          int num = 0;
          foreach (AttachmentSet attachmentSet in this.AttachmentSets)
          {
            sw.WriteLine("\tset \"{0}\"", (object) attachmentSet.Name);
            sw.WriteLine("\t\ttype\t{0}", (object) attachmentSet.Type);
            sw.WriteLine("\t\tmesh\t{0}", string.IsNullOrEmpty(attachmentSet.Mesh) ? (object) "NULL" : (object) ("\"" + attachmentSet.Mesh + "\"\t"));
            sw.WriteLine("\t\ttex\t{0}{1}", string.IsNullOrEmpty(attachmentSet.Texture) ? (object) "NULL" : (object) ("\"" + attachmentSet.Texture + "\"\t"), string.IsNullOrEmpty(attachmentSet.BumpTexture) ? (object) "" : (object) (" : \"" + attachmentSet.BumpTexture + "\""));
            foreach (AttachmentHolder holder in attachmentSet.Holders)
            {
              sw.WriteLine("\t\tholder");
              sw.WriteLine("\t\t\tskel\t{0}", (object) holder.Skeleton);
              sw.WriteLine("\t\t\tpos\t{0}f\t{1}f\t{2}f", (object) GCMDS.Stringify(holder.Position.X), (object) GCMDS.Stringify(holder.Position.Y), (object) GCMDS.Stringify(holder.Position.Z));
              sw.WriteLine("\t\t\trot\t{0}f\t{1}f\t{2}f\t{3}t", (object) GCMDS.Stringify(holder.Rotation.X), (object) GCMDS.Stringify(holder.Rotation.Y), (object) GCMDS.Stringify(holder.Rotation.Z), (object) GCMDS.Stringify(holder.Rotation.W));
              sw.WriteLine("\t\t;");
            }
            sw.WriteLine("\t;");
            if (num != this.AttachmentSets.Count - 1)
              sw.WriteLine();
          }
          sw.WriteLine(";");
          sw.WriteLine();
        }
        if (this.OutfitSets.Count > 0)
        {
          sw.WriteLine("outfitset");
          int num = 0;
          foreach (OutfitSet outfitSet in this.OutfitSets)
          {
            string str1 = "";
            if (!string.IsNullOrEmpty(outfitSet.LinkedSet))
              str1 = " link \"" + outfitSet.LinkedSet + "\"";
            if (!string.IsNullOrEmpty(outfitSet.LinkedSlot))
              str1 = str1 + " " + outfitSet.LinkedSlot;
            sw.WriteLine("\tset \"{0}\"{1}", (object) outfitSet.Name, (object) str1);
            foreach (OutfitSetItem outfitSetItem in outfitSet.Items)
            {
              string str2 = string.IsNullOrEmpty(outfitSetItem.Mesh) ? "NULL" : "\"" + outfitSetItem.Mesh + "\"";
              string str3 = string.IsNullOrEmpty(outfitSetItem.Texture) ? "NULL" : "\"" + outfitSetItem.Texture + "\"";
              string str4 = string.IsNullOrEmpty(outfitSetItem.BumpTexture) ? "" : " : \"" + outfitSetItem.BumpTexture + "\"";
              sw.WriteLine("\t\t{0} {1}{2}", (object) str2, (object) str3, (object) str4);
            }
            sw.WriteLine("\t;");
            if (num != this.OutfitSets.Count - 1)
              sw.WriteLine();
          }
          sw.WriteLine(";");
          sw.WriteLine();
        }
        if (!string.IsNullOrEmpty(this.DefaultOutfit))
        {
          sw.WriteLine("default_outfit \"{0}\"", (object) this.DefaultOutfit);
          sw.WriteLine();
        }
        if (this.DefaultMotion != null && this.DefaultMotionSheet != null)
        {
          string str = string.Join<MotionSheet>(" ", this.DefaultMotionSheet.UnNest<MotionSheet>((Func<MotionSheet, MotionSheet>) (x => x.Parent)).Reverse<MotionSheet>());
          sw.WriteLine("default_motion {0} {1}", (object) str, (object) this.DefaultMotion.Name);
          sw.WriteLine();
        }
        if (this.NameTagBias.HasValue)
        {
          sw.WriteLine("nametag_bias {0}", (object) this.NameTagBias.Value);
          sw.WriteLine();
        }
        if (this.DefaultScale.HasValue)
        {
          sw.WriteLine("default_scale {0}", (object) GCMDS.Stringify(this.DefaultScale.Value));
          sw.WriteLine();
        }
        if (this.AlphaUsed.HasValue)
        {
          sw.WriteLine("alpha_used {0}", this.AlphaUsed.Value ? (object) "true" : (object) "false");
          sw.WriteLine();
        }
        if (this.Effects.Count > 0)
        {
          sw.WriteLine("effectinfo");
          foreach (string effect in this.Effects)
            sw.WriteLine("\t\"{0}\"", (object) effect);
          sw.WriteLine(";");
          sw.WriteLine();
        }
        if (this.DefaultAttachmentSets.Count > 0)
        {
          sw.WriteLine("default_attachment");
          foreach (KeyValuePair<string, AttachmentSet> defaultAttachmentSet in this.DefaultAttachmentSets)
            sw.WriteLine("\t{0}\t\"{1}\"", (object) defaultAttachmentSet.Key, (object) defaultAttachmentSet.Value.Name);
          sw.WriteLine(";");
          sw.WriteLine();
        }
        if (this.Shaders.Count > 0)
        {
          sw.WriteLine("shaderinfo");
          foreach (ShaderInfo shader in this.Shaders)
            sw.WriteLine("\t{0} {1} \"{2}\"", (object) shader.Shader, (object) shader.Type, (object) shader.Options);
          sw.WriteLine(";");
          sw.WriteLine();
        }
        sw.Flush();
        byte[] array = memoryStream.ToArray();
        if (this.CryptoKey != null && this.CryptoKey.Length != 0)
          Xors.Xor(array, this.CryptoKey);
        File.WriteAllBytes(this.FileName, array);
      }
    }

    private void WriteMotionSheet(StreamWriter sw, MotionSheet sheet, int depth)
    {
      string str1 = "\t".Repeat(depth);
      sw.WriteLine("{0}sheet {1}", (object) str1, (object) sheet.Name);
      int num = 0;
      foreach (MSMotion motion in sheet.Motions)
      {
        if (motion.Animations.Count < 2)
        {
          string str2 = motion.Animations.Count > 0 ? string.Join("\t", (IEnumerable<string>) motion.Animations.Single<MSAnimation>().Files) : "";
          sw.WriteLine("{0}\t{1}\t{2};", (object) str1, (object) motion.Name, (object) str2);
        }
        else
        {
          sw.WriteLine("{0}\t{1}", (object) str1, (object) motion.Name);
          foreach (MSAnimation animation in motion.Animations)
            sw.WriteLine("{0}\t\t{1}\t{2}{3}", (object) str1, (object) string.Join("\t", (IEnumerable<string>) animation.Files), (object) animation.Chance, animation == motion.Animations.Last<MSAnimation>() ? (object) ";" : (object) "");
        }
        if (num != sheet.Motions.Count - 1)
          sw.WriteLine();
        ++num;
      }
      if (sheet.SubSheets.Count > 0)
      {
        sw.WriteLine();
        foreach (MotionSheet subSheet in sheet.SubSheets)
          this.WriteMotionSheet(sw, subSheet, depth + 1);
      }
      sw.WriteLine("{0};", (object) str1);
    }

    private static string Stringify(float obj)
    {
      return string.Format((IFormatProvider) Program.NumberFormat, "{0:0.000000}", (object) obj);
    }
  }
}
