// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Model_Viewer.Model
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RYL_Model_Converter.Entity.Animation;
using RYL_Model_Converter.Util;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace RYL_Model_Converter.Model_Viewer
{
  public class Model
  {
    public short? Marker1;
    public short? Marker2;
    public int? PartId;
    public SkeletonPart Skeleton = (SkeletonPart) null;
    private float fps = 10f;
    public Dictionary<string, IEnumerable<AniControllerPack>> Animations = new Dictionary<string, IEnumerable<AniControllerPack>>();
    public IEnumerable<AniControllerPack> ongoingAnimation = (IEnumerable<AniControllerPack>) null;
    private float frame = 0.0f;
    private Texture2D gradientTex = (Texture2D) null;
    public Matrix World = Matrix.Identity;
    public List<ModelPiece> Parts = new List<ModelPiece>();
    public string TexturesFolder;
    private GraphicsDevice GraphicsDevice;
    public bool DrawSkeleton = true;
    public bool DrawSkeletonLinksToVertexes = false;
    public bool DrawMesh = true;
    public bool DrawGlow = true;

    public void LoadContent(GraphicsDevice device)
    {
      this.GraphicsDevice = device;
      foreach (ModelPiece part in this.Parts)
        part.Init(this.GraphicsDevice);
      this.ReloadTextures();
      this.CalcEdges();
    }

    public void InitOnePart(ModelPiece part)
    {
      part.Init(this.GraphicsDevice);
      part.LoadTexture(this.TexturesFolder, this.GraphicsDevice);
      this.CalcEdges();
    }

    public void ReloadTextures()
    {
      foreach (ModelPiece part in this.Parts)
        part.LoadTexture(this.TexturesFolder, this.GraphicsDevice);
      this.gradientTex = this.createGradientTexture();
    }

    private Texture2D createGradientTexture()
    {
      Texture2D gradientTexture = new Texture2D(this.GraphicsDevice, 1, 9);
      Color yellow = Color.Yellow;
      gradientTexture.SetData<Color>(new List<Color>()
      {
        new Color(yellow, 0.1f),
        new Color(yellow, 0.2f),
        new Color(yellow, 0.3f),
        new Color(yellow, 0.5f),
        new Color(yellow, 0.8f),
        new Color(yellow, 0.5f),
        new Color(yellow, 0.3f),
        new Color(yellow, 0.2f),
        new Color(yellow, 0.1f)
      }.ToArray());
      return gradientTexture;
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
      foreach (ModelPiece part in this.Parts)
      {
        BoundingBox edges = part.Edges;
        if ((double) edges.Max.X > (double) x2)
          x2 = edges.Max.X;
        if ((double) edges.Min.X < (double) x1)
          x1 = edges.Min.X;
        if ((double) edges.Max.Y > (double) y2)
          y2 = edges.Max.Y;
        if ((double) edges.Min.Y < (double) y1)
          y1 = edges.Min.Y;
        if ((double) edges.Max.Z > (double) z2)
          z2 = edges.Max.Z;
        if ((double) edges.Min.Z < (double) z1)
          z1 = edges.Min.Z;
      }
      this.Edges = new BoundingBox(new Vector3(x1, y1, z1), new Vector3(x2, y2, z2));
    }

    public void Animate()
    {
      if (this.ongoingAnimation == null)
        return;
      this.frame += (float) ((double) this.fps * (double) Camera.ElapsedTime / 1000.0);
      if ((double) this.frame > (double) this.ongoingAnimation.Max<AniControllerPack>((Func<AniControllerPack, int>) (x => x.FrameCount)))
        this.frame = 0.0f;
      this.Skeleton.Animate(this.ongoingAnimation, this.frame);
      if (this.Skeleton == null)
        throw new Exception("Can't animate if theres no skeleton");
      foreach (ModelPiece part in this.Parts)
        part.Transform(this.Skeleton);
    }

    public void StartAnimate(string animation)
    {
      this.frame = 0.0f;
      this.ongoingAnimation = string.IsNullOrEmpty(animation) ? (IEnumerable<AniControllerPack>) null : this.Animations[animation];
    }

    public void ResetAnimation()
    {
      this.ongoingAnimation = (IEnumerable<AniControllerPack>) null;
      this.frame = 0.0f;
      this.Skeleton.SetBonePositions();
      foreach (ModelPiece part in this.Parts)
        part.AnimatedVertexes.Clear();
    }

    public void Draw(BasicEffect effect)
    {
      effect.World = this.World;
      effect.View = Camera.DefaultCamera.View;
      effect.Projection = Camera.DefaultCamera.Projection;
      effect.VertexColorEnabled = false;
      if (this.DrawSkeleton && this.Skeleton != null)
      {
        effect.Texture = (Texture2D) null;
        effect.TextureEnabled = false;
        effect.VertexColorEnabled = true;
        Stack<KeyValuePair<SkeletonPart, SkeletonPart>> keyValuePairStack = new Stack<KeyValuePair<SkeletonPart, SkeletonPart>>();
        keyValuePairStack.Push(new KeyValuePair<SkeletonPart, SkeletonPart>(this.Skeleton, (SkeletonPart) null));
        int num = this.Skeleton.UnNest<SkeletonPart>((Func<SkeletonPart, IEnumerable<SkeletonPart>>) (s => (IEnumerable<SkeletonPart>) s.SkeletonParts)).Max<SkeletonPart>((Func<SkeletonPart, int>) (t => t.Depth));
        Dictionary<int, Color> dictionary = new Dictionary<int, Color>();
        for (int key = 0; key <= num; ++key)
          dictionary.Add(key, new Color(num < 1 ? 1f : (float) (1.0 - (double) key / (double) num), 0.0f, num < 1 ? 0.0f : (float) key / (float) num));
        while (keyValuePairStack.Count > 0)
        {
          KeyValuePair<SkeletonPart, SkeletonPart> keyValuePair = keyValuePairStack.Pop();
          foreach (SkeletonPart skeletonPart in keyValuePair.Key.SkeletonParts)
            keyValuePairStack.Push(new KeyValuePair<SkeletonPart, SkeletonPart>(skeletonPart, keyValuePair.Key));
          foreach (EffectPass pass in effect.CurrentTechnique.Passes)
          {
            pass.Apply();
            Vector3 position = keyValuePair.Key.Position;
            if (keyValuePair.Value != null)
              this.GraphicsDevice.DrawUserPrimitives<VertexPositionColor>(PrimitiveType.LineList, new VertexPositionColor[2]
              {
                new VertexPositionColor(keyValuePair.Value.Position, dictionary[keyValuePair.Value.Depth]),
                new VertexPositionColor(position, dictionary[keyValuePair.Key.Depth])
              }, 0, 1);
            if (this.DrawSkeletonLinksToVertexes)
            {
              foreach (ModelPiece part in this.Parts)
              {
                VertexPositionNormalTexture[] positionNormalTextureArray = part.AnimatedVertexes.Count < 1 ? part.Vertexes.ToArray() : part.AnimatedVertexes.ToArray();
                if (part.VertexExtraInfo.Count >= 1)
                {
                  for (int index = 0; index < positionNormalTextureArray.Length; ++index)
                  {
                    if (part.VertexExtraInfo[index].Bone1 == keyValuePair.Key.Id)
                      this.GraphicsDevice.DrawUserPrimitives<VertexPositionColor>(PrimitiveType.LineList, new VertexPositionColor[2]
                      {
                        new VertexPositionColor(position, Color.GreenYellow),
                        new VertexPositionColor(positionNormalTextureArray[index].Position, Color.GreenYellow)
                      }, 0, 1);
                    if (part.VertexExtraInfo[index].Bone2 == keyValuePair.Key.Id)
                      this.GraphicsDevice.DrawUserPrimitives<VertexPositionColor>(PrimitiveType.LineList, new VertexPositionColor[2]
                      {
                        new VertexPositionColor(position, Color.Green),
                        new VertexPositionColor(positionNormalTextureArray[index].Position, Color.Green)
                      }, 0, 1);
                  }
                }
              }
            }
          }
        }
      }
      if (this.DrawMesh)
      {
        RasterizerState rasterizerState1 = new RasterizerState()
        {
          CullMode = CullMode.CullCounterClockwiseFace,
          FillMode = FillMode.WireFrame,
          MultiSampleAntiAlias = true
        };
        RasterizerState rasterizerState2 = this.GraphicsDevice.RasterizerState;
        foreach (ModelPiece part in this.Parts)
        {
          effect.Texture = part.LoadedTexture;
          effect.TextureEnabled = part.LoadedTexture != null;
          effect.VertexColorEnabled = part.LineList;
          if (part.WireMode)
            this.GraphicsDevice.RasterizerState = rasterizerState1;
          if (part.AnimatedVertexes.Count < 1)
            this.GraphicsDevice.SetVertexBuffer(part.VertexBuffer);
          this.GraphicsDevice.Indices = part.IndexBuffer;
          foreach (EffectPass pass in effect.CurrentTechnique.Passes)
          {
            pass.Apply();
            this.GraphicsDevice.SamplerStates[0] = part.TextureIsDDS ? SamplerState.AnisotropicWrap : SamplerState.AnisotropicClamp;
            PrimitiveType primitiveType = part.LineList ? PrimitiveType.LineList : PrimitiveType.TriangleList;
            int primitiveCount = part.LineList ? part.Indices.Count / 2 : part.Indices.Count / 3;
            if (part.AnimatedVertexes.Count > 0)
              this.GraphicsDevice.DrawUserIndexedPrimitives<VertexPositionNormalTexture>(primitiveType, part.AnimatedVertexes.ToArray(), 0, part.AnimatedVertexes.Count, part.Indices.ToArray(), 0, primitiveCount);
            else
              this.GraphicsDevice.DrawIndexedPrimitives(primitiveType, 0, 0, primitiveCount);
          }
          if (part.WireMode)
            this.GraphicsDevice.RasterizerState = rasterizerState2;
        }
        rasterizerState1.Dispose();
      }
      if (!this.DrawGlow || !this.Marker1.HasValue || !this.Marker2.HasValue)
        return;
      effect.Texture = (Texture2D) null;
      effect.TextureEnabled = false;
      effect.VertexColorEnabled = true;
      int num1 = 0;
      Vector3 position1 = new Vector3();
      Vector3 position2 = new Vector3();
      foreach (ModelPiece part in this.Parts)
      {
        int num2 = part.AnimatedVertexes.Count > 0 ? part.AnimatedVertexes.Count : (part.ColoredVertexes.Count > 0 ? part.ColoredVertexes.Count : part.Vertexes.Count);
        for (int index = 0; index < num2; ++index)
        {
          Vector3 vector3 = part.AnimatedVertexes.Count > 0 ? part.AnimatedVertexes[index].Position : (part.ColoredVertexes.Count > 0 ? part.ColoredVertexes[index].Position : part.Vertexes[index].Position);
          if (num1 == (int) this.Marker1.Value)
            position1 = vector3;
          else if (num1 == (int) this.Marker2.Value)
            position2 = vector3;
          ++num1;
        }
      }
      foreach (EffectPass pass in effect.CurrentTechnique.Passes)
      {
        pass.Apply();
        this.GraphicsDevice.DrawUserPrimitives<VertexPositionColor>(PrimitiveType.LineList, new VertexPositionColor[2]
        {
          new VertexPositionColor(position1, Color.Yellow),
          new VertexPositionColor(position2, Color.Yellow)
        }, 0, 1);
      }
    }
  }
}
