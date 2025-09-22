// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Entity.Animation.AniController
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace RYL_Model_Converter.Entity.Animation
{
  public class AniController
  {
    public List<AniPosKey> Positions = new List<AniPosKey>();
    public List<AniRotKey> Rotations = new List<AniRotKey>();
    public List<AniScaleKey> Scales = new List<AniScaleKey>();

    public override string ToString()
    {
      return "Rots: " + this.Rotations.Count.ToString() + ", Pos: " + this.Positions.Count.ToString() + ", Scale: " + this.Scales.Count.ToString();
    }

    public Vector3? GetFramePos(float frame)
    {
      if (this.Positions.Count < 1)
        return new Vector3?();
      if ((double) frame <= (double) this.Positions.First<AniPosKey>().Tick)
        return new Vector3?(this.Positions.First<AniPosKey>().Pos);
      if ((double) frame >= (double) this.Positions.Last<AniPosKey>().Tick)
        return new Vector3?(this.Positions.Last<AniPosKey>().Pos);
      for (int index = 0; index < this.Positions.Count - 1; ++index)
      {
        if ((double) frame == (double) this.Positions[index].Tick)
          return new Vector3?(this.Positions[index].Pos);
        if ((double) this.Positions[index].Tick < (double) frame && (double) frame < (double) this.Positions[index + 1].Tick)
        {
          float num = (frame - (float) this.Positions[index].Tick) / (float) ((int) this.Positions[index + 1].Tick - (int) this.Positions[index].Tick);
          return new Vector3?(new Vector3()
          {
            X = (this.Positions[index + 1].Pos.X - this.Positions[index].Pos.X) * num + this.Positions[index].Pos.X,
            Y = (this.Positions[index + 1].Pos.Y - this.Positions[index].Pos.Y) * num + this.Positions[index].Pos.Y,
            Z = (this.Positions[index + 1].Pos.Z - this.Positions[index].Pos.Z) * num + this.Positions[index].Pos.Z
          });
        }
      }
      throw new Exception();
    }

    public Vector3? GetFrameScale(float frame)
    {
      if (this.Scales.Count < 1)
        return new Vector3?();
      if ((double) frame <= (double) this.Scales.First<AniScaleKey>().Tick)
        return new Vector3?(this.Scales.First<AniScaleKey>().Scale);
      if ((double) frame >= (double) this.Scales.Last<AniScaleKey>().Tick)
        return new Vector3?(this.Scales.Last<AniScaleKey>().Scale);
      for (int index = 0; index < this.Scales.Count - 1; ++index)
      {
        if ((double) frame == (double) this.Scales[index].Tick)
          return new Vector3?(this.Scales[index].Scale);
        if ((double) this.Scales[index].Tick < (double) frame && (double) frame < (double) this.Scales[index + 1].Tick)
        {
          float num = (frame - (float) this.Scales[index].Tick) / (float) ((int) this.Scales[index + 1].Tick - (int) this.Scales[index].Tick);
          return new Vector3?(new Vector3()
          {
            X = (this.Scales[index + 1].Scale.X - this.Scales[index].Scale.X) * num + this.Scales[index].Scale.X,
            Y = (this.Scales[index + 1].Scale.Y - this.Scales[index].Scale.Y) * num + this.Scales[index].Scale.Y,
            Z = (this.Scales[index + 1].Scale.Z - this.Scales[index].Scale.Z) * num + this.Scales[index].Scale.Z
          });
        }
      }
      throw new Exception();
    }

    public Quaternion? GetFrameRot(float frame)
    {
      if (this.Rotations.Count < 1)
        return new Quaternion?();
      if ((double) frame <= (double) this.Rotations.First<AniRotKey>().Tick)
        return new Quaternion?(this.Rotations.First<AniRotKey>().Rot);
      if ((double) frame >= (double) this.Rotations.Last<AniRotKey>().Tick)
        return new Quaternion?(this.Rotations.Last<AniRotKey>().Rot);
      for (int index = 0; index < this.Rotations.Count - 1; ++index)
      {
        if ((double) frame == (double) this.Rotations[index].Tick)
          return new Quaternion?(this.Rotations[index].Rot);
        if ((double) this.Rotations[index].Tick < (double) frame && (double) frame < (double) this.Rotations[index + 1].Tick)
        {
          float factor = (frame - (float) this.Rotations[index].Tick) / (float) ((int) this.Rotations[index + 1].Tick - (int) this.Rotations[index].Tick);
          return new Quaternion?(AniController.QuaternionSlerp(this.Rotations[index].Rot, this.Rotations[index + 1].Rot, factor));
        }
      }
      throw new Exception();
    }

    private static Quaternion QuaternionSlerp(Quaternion from, Quaternion to, float factor)
    {
      if ((double) from.W < 0.0)
        from = -from;
      if ((double) to.W < 0.0)
        to = -to;
      float d = (float) ((double) from.X * (double) to.X + (double) from.Y * (double) to.Y + (double) from.Z * (double) to.Z + (double) from.W * (double) to.W);
      if ((double) d < 0.0)
      {
        d = -d;
        to = -to;
      }
      float num = 1f - factor;
      if (1.0 - (double) d > 1.0 / 1000.0)
      {
        float a = (float) Math.Acos((double) d);
        factor = (float) (Math.Sin((double) factor * (double) a) / Math.Sin((double) a));
        num = (float) (Math.Sin((double) num * (double) a) / Math.Sin((double) a));
      }
      return new Quaternion()
      {
        X = (float) ((double) num * (double) from.X + (double) factor * (double) to.X),
        Y = (float) ((double) num * (double) from.Y + (double) factor * (double) to.Y),
        Z = (float) ((double) num * (double) from.Z + (double) factor * (double) to.Z),
        W = (float) ((double) num * (double) from.W + (double) factor * (double) to.W)
      };
    }
  }
}
