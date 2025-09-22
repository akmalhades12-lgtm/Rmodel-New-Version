// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.Animation.AniPosKey
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;

#nullable disable
namespace RYL_Model_Converter.Entity.Animation
{
  public class AniPosKey
  {
    public short Tick;
    public short Crap;
    public Vector3 Pos;

    public override string ToString() => this.Tick.ToString() + " : " + this.Pos.ToString();
  }
}
