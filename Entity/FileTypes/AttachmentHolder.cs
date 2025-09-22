// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.FileTypes.AttachmentHolder
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;

#nullable disable
namespace RYL_Model_Converter.Entity.FileTypes
{
  public class AttachmentHolder
  {
    public string Skeleton;
    public Vector3 Position;
    public Quaternion Rotation;

    public override string ToString() => this.Skeleton ?? "<none>";
  }
}
