// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Model_Viewer.ModelPiece
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RYL_Model_Converter.Entity.Animation;
using RYL_Model_Converter.GUI.Popup;
using RYL_Model_Converter.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

#nullable disable
namespace RYL_Model_Converter.Model_Viewer
{
  public class ModelPiece
  {
    public List<VertexPositionNormalTexture> Vertexes = new List<VertexPositionNormalTexture>();
    public List<VertexPositionColor> ColoredVertexes = new List<VertexPositionColor>();
    public List<RYL_Model_Converter.Model_Viewer.VertexExtraInfo> VertexExtraInfo = new List<RYL_Model_Converter.Model_Viewer.VertexExtraInfo>();
    public List<VertexPositionNormalTexture> AnimatedVertexes = new List<VertexPositionNormalTexture>();
    public List<short> Indices = new List<short>();
    public string Texture;
    public string BumpTexture;
    public byte[] TextureByte;
    public string LastTextureFullPath;
    public bool TextureIsDDS;
    public string Name;
    public VertexBuffer VertexBuffer;
    public IndexBuffer IndexBuffer;
    public Texture2D LoadedTexture;
    public bool LineList;
    public bool WireMode;

    public void Init(GraphicsDevice graphics)
    {
      this.CalcEdges();
      if (this.Vertexes.Count > 0)
      {
        this.VertexBuffer = new VertexBuffer(graphics, typeof (VertexPositionNormalTexture), this.Vertexes.Count, BufferUsage.WriteOnly);
        this.VertexBuffer.SetData<VertexPositionNormalTexture>(this.Vertexes.ToArray());
      }
      else
      {
        this.VertexBuffer = new VertexBuffer(graphics, typeof (VertexPositionColor), this.ColoredVertexes.Count, BufferUsage.WriteOnly);
        this.VertexBuffer.SetData<VertexPositionColor>(this.ColoredVertexes.ToArray());
      }
      this.IndexBuffer = new IndexBuffer(graphics, IndexElementSize.SixteenBits, this.Indices.Count, BufferUsage.WriteOnly);
      this.IndexBuffer.SetData<short>(this.Indices.ToArray());
    }

    public BoundingBox Edges { get; private set; }

    private void CalcEdges()
    {
      float x1 = float.MaxValue;
      float y1 = float.MaxValue;
      float z1 = float.MaxValue;
      float x2 = float.MinValue;
      float y2 = float.MinValue;
      float z2 = float.MinValue;
      if (this.Vertexes.Count > 0)
      {
        for (int index = 0; index < this.Vertexes.Count; ++index)
        {
          Vector3 position = this.Vertexes[index].Position;
          if ((double) position.X > (double) x2)
            x2 = position.X;
          if ((double) position.X < (double) x1)
            x1 = position.X;
          if ((double) position.Y > (double) y2)
            y2 = position.Y;
          if ((double) position.Y < (double) y1)
            y1 = position.Y;
          if ((double) position.Z > (double) z2)
            z2 = position.Z;
          if ((double) position.Z < (double) z1)
            z1 = position.Z;
        }
      }
      else
      {
        for (int index = 0; index < this.ColoredVertexes.Count; ++index)
        {
          Vector3 position = this.ColoredVertexes[index].Position;
          if ((double) position.X > (double) x2)
            x2 = position.X;
          if ((double) position.X < (double) x1)
            x1 = position.X;
          if ((double) position.Y > (double) y2)
            y2 = position.Y;
          if ((double) position.Y < (double) y1)
            y1 = position.Y;
          if ((double) position.Z > (double) z2)
            z2 = position.Z;
          if ((double) position.Z < (double) z1)
            z1 = position.Z;
        }
      }
      this.Edges = new BoundingBox(new Vector3(x1, y1, z1), new Vector3(x2, y2, z2));
    }

    public void LoadTexture(string path, GraphicsDevice graphics)
    {
      if (this.TextureByte != null)
      {
        if (this.TextureIsDDS)
        {
          using (MemoryStream memoryStream = new MemoryStream(this.TextureByte))
            DdsLibrary.DDSFromStream((Stream) memoryStream, graphics, 0, false, out this.LoadedTexture);
        }
        else
        {
          using (MemoryStream memoryStream = new MemoryStream(this.TextureByte))
            this.LoadedTexture = Texture2D.FromStream(graphics, (Stream) memoryStream);
        }
      }
      else if (string.IsNullOrEmpty(this.Texture))
      {
        this.LoadedTexture = (Texture2D) null;
      }
      else
      {
        string path1 = string.IsNullOrEmpty(path) ? this.Texture : Path.Combine(path, this.Texture);
        string withoutExtension = Path.GetFileNameWithoutExtension(path1);
        if (!string.IsNullOrEmpty(path))
        {
          string[] files1 = Directory.GetFiles(path, withoutExtension + ".dds");
          if (files1.Length < 1)
          {
            string[] files2 = Directory.GetFiles(path, withoutExtension + ".*");
            if (files2.Length != 0 && !((IEnumerable<string>) files2).Contains<string>(path1, (IEqualityComparer<string>) StringComparer.CurrentCultureIgnoreCase))
              path1 = files2[0];
          }
          else
            path1 = files1[0];
        }
        this.TextureIsDDS = Path.GetExtension(path1).ToLower() == ".dds";
        this.LastTextureFullPath = path1;
        try
        {
          byte[] buffer = File.ReadAllBytes(path1);
          using (MemoryStream memoryStream = new MemoryStream(buffer))
          {
            if (this.TextureIsDDS)
            {
              buffer[0] = (byte) 68;
              buffer[1] = (byte) 68;
              buffer[2] = (byte) 83;
              buffer[3] = (byte) 32;
              DdsLibrary.DDSFromStream((Stream) memoryStream, graphics, 0, false, out this.LoadedTexture);
            }
            else
              this.LoadedTexture = Texture2D.FromStream(graphics, (Stream) memoryStream);
          }
        }
        catch (Exception ex)
        {
          this.Texture = (string) null;
          LogDetailView.Instance.AddInfo(ex.ToString());
        }
      }
    }

    public void Transform(SkeletonPart rootBone)
    {
      this.AnimatedVertexes.Clear();
      for (int index = 0; index < this.VertexExtraInfo.Count; ++index)
      {
        RYL_Model_Converter.Model_Viewer.VertexExtraInfo e = this.VertexExtraInfo[index];
        Matrix transformedBone1 = rootBone.FindNested<SkeletonPart>((Func<SkeletonPart, IEnumerable<SkeletonPart>>) (a => (IEnumerable<SkeletonPart>) a.SkeletonParts), (Func<SkeletonPart, bool>) (a => a.Id == e.Bone1)).TransformedBone;
        Matrix transformedBone2 = rootBone.FindNested<SkeletonPart>((Func<SkeletonPart, IEnumerable<SkeletonPart>>) (a => (IEnumerable<SkeletonPart>) a.SkeletonParts), (Func<SkeletonPart, bool>) (a => a.Id == e.Bone2)).TransformedBone;
        Vector3 position = this.Vertexes[index].Position;
        float bone1Weight = e.Bone1Weight;
        float num1 = 1f - bone1Weight;
        float num2 = (float) ((double) bone1Weight * (double) transformedBone1.M11 + (double) num1 * (double) transformedBone2.M11);
        float num3 = (float) ((double) bone1Weight * (double) transformedBone1.M21 + (double) num1 * (double) transformedBone2.M21);
        float num4 = (float) ((double) bone1Weight * (double) transformedBone1.M31 + (double) num1 * (double) transformedBone2.M31);
        float num5 = (float) ((double) bone1Weight * (double) transformedBone1.M41 + (double) num1 * (double) transformedBone2.M41);
        float x = (float) ((double) position.X * (double) num2 + (double) position.Y * (double) num3 + (double) position.Z * (double) num4) + num5;
        float num6 = (float) ((double) bone1Weight * (double) transformedBone1.M12 + (double) num1 * (double) transformedBone2.M12);
        float num7 = (float) ((double) bone1Weight * (double) transformedBone1.M22 + (double) num1 * (double) transformedBone2.M22);
        float num8 = (float) ((double) bone1Weight * (double) transformedBone1.M32 + (double) num1 * (double) transformedBone2.M32);
        float num9 = (float) ((double) bone1Weight * (double) transformedBone1.M42 + (double) num1 * (double) transformedBone2.M42);
        float y = (float) ((double) position.X * (double) num6 + (double) position.Y * (double) num7 + (double) position.Z * (double) num8) + num9;
        float num10 = (float) ((double) bone1Weight * (double) transformedBone1.M13 + (double) num1 * (double) transformedBone2.M13);
        float num11 = (float) ((double) bone1Weight * (double) transformedBone1.M23 + (double) num1 * (double) transformedBone2.M23);
        float num12 = (float) ((double) bone1Weight * (double) transformedBone1.M33 + (double) num1 * (double) transformedBone2.M33);
        float num13 = (float) ((double) bone1Weight * (double) transformedBone1.M43 + (double) num1 * (double) transformedBone2.M43);
        float z = (float) ((double) position.X * (double) num10 + (double) position.Y * (double) num11 + (double) position.Z * (double) num12) + num13;
        this.AnimatedVertexes.Add(this.Vertexes[index] with
        {
          Position = new Vector3(x, y, z)
        });
      }
    }
  }
}
