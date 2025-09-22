// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.FileTypes.MSMotion
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using System.Collections.Generic;

#nullable disable
namespace RYL_Model_Converter.Entity.FileTypes
{
  public class MSMotion
  {
    public string Name;
    public List<MSAnimation> Animations = new List<MSAnimation>();

    public override string ToString() => this.Name;
  }
}
