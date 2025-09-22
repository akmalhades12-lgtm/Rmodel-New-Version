// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.Animation.SkeletonPart
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

#nullable disable
namespace RYL_Model_Converter.Entity.Animation
{
  public class SkeletonPart
  {
    public int Id;
    public int SkeletonGroup = 0;
    public int RelativeId;
    public string Name;
    public Matrix World = Matrix.Identity;
    public Matrix AnimatedWorld = Matrix.Identity;
    public Matrix OrigWorld = Matrix.Identity;
    public Matrix Deformer = Matrix.Identity;
    public Matrix DeformerLink = Matrix.Identity;
    public List<SkeletonPart> SkeletonParts = new List<SkeletonPart>();
    public SkeletonPart Parent = (SkeletonPart) null;
    public Matrix TransformedBone;
    public int Depth = 0;
    public Vector3 Position;
    private Vector3 ani_pos;
    private Quaternion ani_rot;
    private Vector3 ani_scale;
    private Vector3 orig_ani_pos;
    private Quaternion orig_ani_rot;
    private Vector3 orig_ani_scale;

    public void SetBonePositions()
    {
      this.Depth = this.Parent == null ? 0 : this.Parent.Depth + 1;
      this.World = this.AnimatedWorld = this.GetAbsoluteWorld();
      this.Position = this.World.Translation;
      this.OrigWorld.Decompose(out this.orig_ani_scale, out this.orig_ani_rot, out this.orig_ani_pos);
      foreach (SkeletonPart skeletonPart in this.SkeletonParts)
        skeletonPart.SetBonePositions();
    }

    public Matrix GetAbsoluteWorld()
    {
      Matrix origWorld = this.OrigWorld;
      if (this.Parent != null)
        origWorld *= this.Parent.GetAbsoluteWorld();
      return origWorld;
    }

    public void Animate(IEnumerable<AniControllerPack> packs, float frame, SkeletonPart parent = null)
    {
      AniControllerPack aniControllerPack = packs.SingleOrDefault<AniControllerPack>((Func<AniControllerPack, bool>) (x => x.Id == this.SkeletonGroup));
      AniController controller = aniControllerPack == null ? (AniController) null : aniControllerPack.GetController(this.RelativeId);
      Vector3? nullable1 = controller == null ? new Vector3?() : controller.GetFramePos(frame);
      Quaternion? nullable2 = controller == null ? new Quaternion?() : controller.GetFrameRot(frame);
      Vector3? nullable3 = controller == null ? new Vector3?() : controller.GetFrameScale(frame);
      this.ani_pos = nullable1.GetValueOrDefault(this.orig_ani_pos);
      this.ani_scale = nullable3.GetValueOrDefault(this.orig_ani_scale);
      this.ani_rot = nullable2.GetValueOrDefault(this.orig_ani_rot);
      this.AnimatedWorld = Matrix.CreateFromQuaternion(this.ani_rot) * Matrix.CreateTranslation(this.ani_pos);
      if (parent != null)
        this.AnimatedWorld *= parent.AnimatedWorld;
      this.TransformedBone = Matrix.Invert(this.World) * this.AnimatedWorld;
      this.Position = this.AnimatedWorld.Translation;
      foreach (SkeletonPart skeletonPart in this.SkeletonParts)
        skeletonPart.Animate(packs, frame, this);
    }

    public void DebugSkeleton(SkeletonPart parent = null, int step = 0)
    {
      string str = "";
      for (int index = 0; index < step; ++index)
        str += "|  ";
      Debug.WriteLine(str + this.Name + " : " + this.Position.ToString() + "/");
      foreach (SkeletonPart skeletonPart in this.SkeletonParts)
        skeletonPart.DebugSkeleton(this, step + 1);
    }
  }
}
