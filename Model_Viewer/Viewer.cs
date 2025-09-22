// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Model_Viewer.Viewer
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using RYL_Model_Converter.Properties;
using RYL_Model_Converter.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;

#nullable disable
namespace RYL_Model_Converter.Model_Viewer
{
  public class Viewer : GraphicsDeviceControl
  {
    internal Model model = (Model) null;
    internal List<Model> extraModels = new List<Model>();
    private Camera camera = (Camera) null;
    private int _lastMouseX;
    private int _lastMouseY;
    private Vector3 modelSize;
    private Stopwatch gameTime;
    private bool _moved = false;
    private bool _wire = false;
    private bool _modelOpen = false;
    private bool _vertexes = false;
    private bool _turningLeft = false;
    private bool _turningRight = false;
    private SpriteBatch spriteBatch;
    internal VertexHandler vertexHandler = new VertexHandler();
    private RasterizerState meshRaster = new RasterizerState()
    {
      CullMode = CullMode.CullCounterClockwiseFace,
      FillMode = FillMode.Solid,
      MultiSampleAntiAlias = true
    };
    private OriginModel identMesh;
    internal ContentManager Content;
    private BasicEffect effect;
    private bool mouseVisible = true;

    public Viewer()
    {
      ApplicationIdleHandler.Handlers.Add((Action) (() => this.Invalidate()));
      this.camera = new Camera(new Vector3(0.0f, 0.0f, 0.0f), Vector3.Forward);
      this.camera.WindowChanged(this.Width, this.Height);
      this.camera.Update();
      Camera.DefaultCamera = this.camera;
      this.MouseWheel += new MouseEventHandler(this.Viewer_MouseWheel);
      this.Click += new EventHandler(this.Viewer_Click);
      this.DoubleClick += new EventHandler(this.Viewer_DoubleClick);
      this.Orbit = true;
      this.Animation = true;
    }

    internal void OpenModel(Model rylModel)
    {
      this.extraModels.Clear();
      this.DisplayError = (string) null;
      if (rylModel == null)
      {
        this.model = (Model) null;
      }
      else
      {
        this._modelOpen = false;
        MouseState state = Mouse.GetState();
        this._lastMouseX = state.X;
        this._lastMouseY = state.Y;
        this.model = rylModel;
        this.model.LoadContent(this.GraphicsDevice);
        this.CreateCamera();
        this._modelOpen = true;
      }
      this.vertexHandler.OpenModel(this.model);
    }

    private void CreateCamera()
    {
      float y = this.model.Edges.Max.Y - this.model.Edges.Min.Y;
      float z = this.model.Edges.Max.X - this.model.Edges.Min.X;
      this.modelSize = new Vector3(this.model.Edges.Max.Z - this.model.Edges.Min.Z, y, z);
      float num = z / (float) Math.Tan(0.34906585299960913);
      this.camera = new Camera(new Vector3(0.0f, this.model.Edges.Min.Y + y / 2f, -1f * num), Vector3.Forward);
      this.camera.WindowChanged(this.Width, this.Height);
      this.camera.Update();
      Camera.DefaultCamera = this.camera;
    }

    internal void AddModel(Model model)
    {
      model.LoadContent(this.GraphicsDevice);
      this.extraModels.Add(model);
    }

    private void Viewer_MouseWheel(object sender, MouseEventArgs e)
    {
      if (this.model == null || !this._modelOpen)
        return;
      this.camera.Walk(-0.01f * (Math.Min(Math.Max(Vector3.Distance(this.modelSize / 20000f * this.camera.Position, Vector3.Zero), 1f), 100f) * ((Control.ModifierKeys & System.Windows.Forms.Keys.Shift) == System.Windows.Forms.Keys.Shift ? 0.1f : ((Control.ModifierKeys & System.Windows.Forms.Keys.Control) == System.Windows.Forms.Keys.Control ? 2f : 1f))) * (float) e.Delta);
    }

    private void Viewer_Click(object sender, EventArgs e)
    {
      System.Drawing.Point client = this.PointToClient(Control.MousePosition);
      this.vertexHandler.HandleClick(client.X, client.Y);
    }

    private void Viewer_DoubleClick(object sender, EventArgs e) => this.CreateCamera();

    protected void UpdateContent()
    {
      Camera.ElapsedTime = (float) this.gameTime.Elapsed.TotalMilliseconds;
      System.Drawing.Point client = this.PointToClient(Control.MousePosition);
      Vector2 vector2 = new Vector2((float) (client.X - this._lastMouseX), (float) (client.Y - this._lastMouseY));
      if (this.DisplayRectangle.Contains(client))
      {
        if ((double) vector2.X != 0.0 || (double) vector2.Y != 0.0)
          this._moved = true;
        if ((Control.MouseButtons & MouseButtons.Right) == MouseButtons.Right)
        {
          if (this._moved)
          {
            if (this.IsMouseVisible)
              this.IsMouseVisible = false;
            this.camera.Orbit((float) (this._lastMouseX - client.X), (float) (client.Y - this._lastMouseY));
            System.Drawing.Point screen = this.PointToScreen(new System.Drawing.Point()
            {
              X = this._lastMouseX,
              Y = this._lastMouseY
            });
            Win32.SetCursorPos(screen.X, screen.Y);
          }
        }
        else if ((Control.MouseButtons & MouseButtons.Middle) == MouseButtons.Middle)
        {
          if (this._moved)
          {
            if (this.IsMouseVisible)
              this.IsMouseVisible = false;
            this.camera.RotateByMouse(new Vector3((float) (this._lastMouseX - client.X), (float) (client.Y - this._lastMouseY), 0.0f));
            System.Drawing.Point screen = this.PointToScreen(new System.Drawing.Point()
            {
              X = this._lastMouseX,
              Y = this._lastMouseY
            });
            Win32.SetCursorPos(screen.X, screen.Y);
          }
        }
        else
        {
          this._lastMouseX = client.X;
          this._lastMouseY = client.Y;
          if (!this.IsMouseVisible)
            this.IsMouseVisible = true;
        }
        float num = (Control.ModifierKeys & System.Windows.Forms.Keys.Shift) == System.Windows.Forms.Keys.Shift ? 0.05f : ((Control.ModifierKeys & System.Windows.Forms.Keys.Control) == System.Windows.Forms.Keys.Control ? 0.0005f : 0.005f);
        if (Win32.IsKeyDown(87))
          this.camera.Walk(-240f * num);
        if (Win32.IsKeyDown(83))
          this.camera.Walk(240f * num);
        if (Win32.IsKeyDown(65))
          this.camera.Strafe(-240f * num);
        if (Win32.IsKeyDown(68))
          this.camera.Strafe(240f * num);
        if (Win32.IsKeyDown(81))
          this.camera.Land(240f * num);
        if (Win32.IsKeyDown(69))
          this.camera.Fly(240f * num);
      }
      else if (this.Orbit)
        this.camera.Orbit(Settings.Default.CameraOrbitingSpeed, 0.0f);
      this.camera.Update();
      if ((Control.MouseButtons & MouseButtons.Right) != MouseButtons.Right && (Control.MouseButtons & MouseButtons.Middle) != MouseButtons.Middle && !this.IsMouseVisible)
        this.IsMouseVisible = true;
      this.gameTime.Restart();
    }

    protected bool IsMouseVisible
    {
      get => this.mouseVisible;
      set
      {
        this.mouseVisible = value;
        if (this.mouseVisible)
          Cursor.Show();
        else
          Cursor.Hide();
      }
    }

    protected bool IsActive => this.Focused;

    protected override void Draw()
    {
      this.GraphicsDevice.Clear(new Microsoft.Xna.Framework.Color((uint) this.BackColor.ToArgb()));
      this.GraphicsDevice.RasterizerState = new RasterizerState()
      {
        CullMode = this.meshRaster.CullMode,
        FillMode = this.meshRaster.FillMode,
        MultiSampleAntiAlias = this.meshRaster.MultiSampleAntiAlias
      };
      this.GraphicsDevice.BlendState = BlendState.NonPremultiplied;
      this.GraphicsDevice.DepthStencilState = DepthStencilState.Default;
      if (this.model != null && this._modelOpen)
      {
        this.model.DrawSkeleton = this.Bones;
        if (this.IdentMesh && this.identMesh != null)
          this.identMesh.Draw((GameTime) null);
        if (this.Animation)
          this.model.Animate();
        this.model.Draw(this.effect);
        foreach (Model extraModel in this.extraModels)
        {
          extraModel.DrawSkeleton = this.Bones;
          if (this.Animation)
            extraModel.Animate();
          extraModel.Draw(this.effect);
        }
      }
      this.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.NonPremultiplied);
      if (this._vertexes)
        this.vertexHandler.Draw(this.spriteBatch);
      this.spriteBatch.End();
    }

    protected override void OnInvalidated(InvalidateEventArgs e)
    {
      this.UpdateContent();
      base.OnInvalidated(e);
    }

    protected override void Unload() => this.gameTime = (Stopwatch) null;

    protected override void Initialize()
    {
      this.Content = (ContentManager) new ResourceContentManager((System.IServiceProvider) this.Services, Resources.ResourceManager);
      this.gameTime = Stopwatch.StartNew();
      Mouse.WindowHandle = this.Handle;
      this.spriteBatch = new SpriteBatch(this.GraphicsDevice);
      this.GraphicsDevice.RasterizerState = new RasterizerState()
      {
        CullMode = this.meshRaster.CullMode,
        FillMode = this.meshRaster.FillMode,
        MultiSampleAntiAlias = this.meshRaster.MultiSampleAntiAlias
      };
      this.identMesh = new OriginModel();
      this.identMesh.Initialize(this.GraphicsDevice);
      this.vertexHandler.Init(this.GraphicsDevice);
      this.effect = new BasicEffect(this.GraphicsDevice);
      if (this.model != null)
        this.model.LoadContent(this.GraphicsDevice);
      foreach (Model extraModel in this.extraModels)
        extraModel.LoadContent(this.GraphicsDevice);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
      base.OnMouseDown(e);
      if (this.Focused)
        return;
      this.Focus();
    }

    protected override void Dispose(bool disposing)
    {
      this.Unload();
      base.Dispose(disposing);
      this.IsMouseVisible = true;
    }

    public void TurnRight(bool? on = null)
    {
      if (this.model == null || !this._modelOpen)
        return;
      if (!on.HasValue)
        this.model.World *= Matrix.CreateRotationY(0.05f);
      else
        this._turningRight = on.Value;
    }

    public void TurnLeft(bool? on = null)
    {
      if (this.model == null || !this._modelOpen)
        return;
      if (!on.HasValue)
        this.model.World *= Matrix.CreateRotationY(-0.05f);
      else
        this._turningLeft = on.Value;
    }

    public bool Wire
    {
      get => this._wire;
      set
      {
        if (value)
          this.meshRaster = new RasterizerState()
          {
            CullMode = CullMode.None,
            FillMode = FillMode.WireFrame,
            MultiSampleAntiAlias = true
          };
        else
          this.meshRaster = new RasterizerState()
          {
            CullMode = CullMode.CullCounterClockwiseFace,
            FillMode = FillMode.Solid,
            MultiSampleAntiAlias = true
          };
        this._wire = value;
      }
    }

    public bool Bones { get; set; }

    public bool Vertexes
    {
      get => this._vertexes;
      set => this._vertexes = value;
    }

    public bool Orbit { get; set; }

    public bool IdentMesh { get; set; }

    public bool Animation { get; set; }

    protected override void OnKeyPress(KeyPressEventArgs e)
    {
      if (e.KeyChar == '\t')
        e.Handled = true;
      base.OnKeyPress(e);
    }

    protected override void OnResize(EventArgs e)
    {
      base.OnResize(e);
      if (Camera.DefaultCamera == null)
        return;
      Camera.DefaultCamera.WindowChanged(this.Width, this.Height);
    }
  }
}
