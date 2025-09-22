// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.FileTypes.MotionSheet
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using System.Collections.Generic;

#nullable disable
namespace RYL_Model_Converter.Entity.FileTypes
{
  public class MotionSheet
  {
    public string Name;
    public List<MSMotion> Motions = new List<MSMotion>();
    public List<MotionSheet> SubSheets = new List<MotionSheet>();
    public MotionSheet Parent = (MotionSheet) null;

    public override string ToString()
    {
      return (this.Parent != null ? this.Parent.ToString() + "/" : "") + this.Name;
    }
  }
}
