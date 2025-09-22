// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.FileTypes.BaseFileType
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using RYL_Model_Converter.Model_Viewer;

#nullable disable
namespace RYL_Model_Converter.Entity.FileTypes
{
  internal abstract class BaseFileType
  {
    public Model Model = (Model) null;

    public abstract void Load(string filename);

    public abstract void Save(string filename);
  }
}
