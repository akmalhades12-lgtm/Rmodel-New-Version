// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Model_Viewer.VertexHandler
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

#nullable disable
namespace RYL_Model_Converter.Model_Viewer
{
  internal class VertexHandler
  {
    private GraphicsDevice graphics = (GraphicsDevice) null;
    private Model model = (Model) null;
    private Texture2D texture = (Texture2D) null;
    private const int tex_position_offset = 2;
    private const int tex_size = 5;
    public List<int> SelectedVertexes = new List<int>();

    public event EventHandler VertexSelected;

    public void Init(GraphicsDevice dev)
    {
      this.graphics = dev;
      this.texture = this.createVertexTexture();
    }

    private Texture2D createVertexTexture()
    {
      Texture2D vertexTexture = new Texture2D(this.graphics, 5, 5);
      List<Color> colorList = new List<Color>();
      for (int index1 = 0; index1 < vertexTexture.Width; ++index1)
      {
        for (int index2 = 0; index2 < vertexTexture.Height; ++index2)
          colorList.Add(Color.White);
      }
      vertexTexture.SetData<Color>(colorList.ToArray());
      return vertexTexture;
    }

    public void HandleClick(int x, int y)
    {
      if (!this.EnableSelecting.HasValue || this.model == null)
        return;
      Point point = new Point(x, y);
      float num1 = 1f;
      int? nullable1 = new int?();
      int num2 = 0;
      foreach (ModelPiece part in this.model.Parts)
      {
        for (int index = 0; index < part.Vertexes.Count; ++index)
        {
          Vector3 vector3 = this.graphics.Viewport.Project((part.AnimatedVertexes.Count > 0 ? part.AnimatedVertexes[index] : part.Vertexes[index]).Position, Camera.DefaultCamera.Projection, Camera.DefaultCamera.View, this.model.World);
          if (new Rectangle((int) vector3.X - 2, (int) vector3.Y - 2, 5, 5).Contains(point) && (double) vector3.Z < (double) num1)
          {
            num1 = vector3.Z;
            nullable1 = new int?(num2);
          }
          ++num2;
        }
      }
      if (!nullable1.HasValue)
        return;
      int? nullable2;
      if (this.EnableSelecting.Value == 1)
      {
        this.model.Marker1 = new short?((short) nullable1.Value);
      }
      else
      {
        nullable2 = this.EnableSelecting;
        if (nullable2.Value == 2)
          this.model.Marker2 = new short?((short) nullable1.Value);
      }
      if (this.VertexSelected != null)
        this.VertexSelected((object) this, (EventArgs) null);
      nullable2 = new int?();
      this.EnableSelecting = nullable2;
    }

    public int? EnableSelecting { get; set; }

    public void OpenModel(Model rylModel)
    {
      this.model = rylModel;
      this.SelectedVertexes.Clear();
    }

    public void Draw(SpriteBatch sprites)
    {
      if (this.model == null)
        return;
      int num1 = 0;
      Vector2? nullable1 = new Vector2?();
      Vector2? nullable2 = new Vector2?();
      foreach (ModelPiece part in this.model.Parts)
      {
        int num2 = part.AnimatedVertexes.Count > 0 ? part.AnimatedVertexes.Count : (part.ColoredVertexes.Count > 0 ? part.ColoredVertexes.Count : part.Vertexes.Count);
        for (int index = 0; index < num2; ++index)
        {
          Vector3 vector3 = this.graphics.Viewport.Project(part.AnimatedVertexes.Count > 0 ? part.AnimatedVertexes[index].Position : (part.ColoredVertexes.Count > 0 ? part.ColoredVertexes[index].Position : part.Vertexes[index].Position), Camera.DefaultCamera.Projection, Camera.DefaultCamera.View, this.model.World);
          Vector2 position = new Vector2(vector3.X - 2f, vector3.Y - 2f);
          Color purple = Color.Purple;
          if (this.model.Marker1.HasValue && (int) this.model.Marker1.Value == num1)
            nullable1 = new Vector2?(position);
          else if (this.model.Marker2.HasValue && (int) this.model.Marker2.Value == num1)
            nullable2 = new Vector2?(position);
          else if ((double) vector3.Z < 1.0 && (double) vector3.Z > 0.0)
            sprites.Draw(this.texture, position, purple);
          ++num1;
        }
      }
      if (nullable1.HasValue)
        sprites.Draw(this.texture, nullable1.Value, Color.Red);
      if (!nullable2.HasValue)
        return;
      sprites.Draw(this.texture, nullable2.Value, Color.Blue);
    }
  }
}
