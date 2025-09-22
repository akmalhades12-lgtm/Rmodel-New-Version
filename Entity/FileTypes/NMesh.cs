// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.FileTypes.NMesh
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

#nullable disable
namespace RYL_Model_Converter.Entity.FileTypes
{
  internal class NMesh : BaseFileType
  {
    public bool IsCollision { get; set; }

    public bool IsLight { get; set; }

    public override void Load(string filename)
    {
    }

    public override void Save(string filename)
    {
    }
  }
}
