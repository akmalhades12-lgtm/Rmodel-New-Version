// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.FileTypes.OutfitSet
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using System;
using System.Collections.Generic;

#nullable disable
namespace RYL_Model_Converter.Entity.FileTypes
{
  public class OutfitSet : IComparable<OutfitSet>
  {
    public string Name;
    public List<OutfitSetItem> Items = new List<OutfitSetItem>();
    public string LinkedSet;
    public string LinkedSlot;

    public override string ToString()
    {
      return this.Name + (this.LinkedSet != null ? " link " + this.LinkedSet + (this.LinkedSlot != null ? " " + this.LinkedSlot : "") : "");
    }

    public int CompareTo(OutfitSet other)
    {
      if (this.Name == other.Name)
        return 0;
      if (this.Name == "DEFAULT")
        return -1;
      if (other.Name == "DEFAULT")
        return 1;
      if (this.Name.StartsWith("FACE") && other.Name.StartsWith("FACE"))
        return 0;
      if (this.Name.StartsWith("FACE"))
        return -1;
      if (other.Name.StartsWith("FACE"))
        return 1;
      if (this.Name.StartsWith("HAIR") && other.Name.StartsWith("HAIR"))
        return 0;
      if (this.Name.StartsWith("HAIR"))
        return -1;
      return other.Name.StartsWith("HAIR") ? 1 : 0;
    }
  }
}
