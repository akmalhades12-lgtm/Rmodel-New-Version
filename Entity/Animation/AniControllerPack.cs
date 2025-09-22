// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.Animation.AniControllerPack
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using System.Collections.Generic;

#nullable disable
namespace RYL_Model_Converter.Entity.Animation
{
  public class AniControllerPack
  {
    public Dictionary<int, AniController> Controllers = new Dictionary<int, AniController>();

    public int FrameCount { get; set; }

    public int Id { get; set; }

    public AniController GetController(int bone)
    {
      return !this.Controllers.ContainsKey(bone) ? (AniController) null : this.Controllers[bone];
    }

    public void AddController(AniController cnt, int bone) => this.Controllers.Add(bone, cnt);
  }
}
