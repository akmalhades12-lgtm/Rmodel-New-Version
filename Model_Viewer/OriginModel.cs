// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Model_Viewer.OriginModel
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

#nullable disable
namespace RYL_Model_Converter.Model_Viewer
{
  internal class OriginModel
  {
    public OriginModel.Part[] Parts;
    private GraphicsDevice GraphicsDevice;

    public OriginModel() => this.Parts = new OriginModel.Part[2];

    public void Initialize(GraphicsDevice device)
    {
      this.GraphicsDevice = device;
      for (int index = 0; index < 2; ++index)
        this.Parts[index] = new OriginModel.Part()
        {
          effect = new BasicEffect(this.GraphicsDevice)
          {
            VertexColorEnabled = true,
            World = Matrix.Identity
          }
        };
      Color lightBlue = Color.LightBlue;
      this.Parts[0].vertexes = new VertexPositionColor[3]
      {
        new VertexPositionColor(new Vector3(-50f, 0.0f, -200f), lightBlue),
        new VertexPositionColor(new Vector3(0.0f, 0.0f, 200f), lightBlue),
        new VertexPositionColor(new Vector3(50f, 0.0f, -200f), lightBlue)
      };
      this.Parts[0].indicles = new short[6]
      {
        (short) 0,
        (short) 1,
        (short) 2,
        (short) 0,
        (short) 2,
        (short) 1
      };
      Color lightPink = Color.LightPink;
      this.Parts[1].vertexes = new VertexPositionColor[3]
      {
        new VertexPositionColor(new Vector3(-200f, 1f, 50f), lightPink),
        new VertexPositionColor(new Vector3(200f, 1f, 0.0f), lightPink),
        new VertexPositionColor(new Vector3(-200f, 1f, -50f), lightPink)
      };
      this.Parts[1].indicles = new short[6]
      {
        (short) 0,
        (short) 1,
        (short) 2,
        (short) 0,
        (short) 2,
        (short) 1
      };
    }

    public void Draw(GameTime gameTime)
    {
      foreach (OriginModel.Part part in this.Parts)
      {
        part.effect.World = Matrix.Identity * Matrix.CreateScale(0.2f);
        part.effect.View = Camera.DefaultCamera.View;
        part.effect.Projection = Camera.DefaultCamera.Projection;
        foreach (EffectPass pass in part.effect.CurrentTechnique.Passes)
        {
          pass.Apply();
          this.GraphicsDevice.DrawUserIndexedPrimitives<VertexPositionColor>(PrimitiveType.TriangleList, part.vertexes, 0, part.vertexes.Length, part.indicles, 0, part.indicles.Length / 3);
        }
      }
    }

    public class Part
    {
      public BasicEffect effect;
      public VertexPositionColor[] vertexes;
      public short[] indicles;
    }
  }
}
