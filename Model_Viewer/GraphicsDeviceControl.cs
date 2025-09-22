// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Model_Viewer.GraphicsDeviceControl
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework.Graphics;
using RYL_Model_Converter.Util;
using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

#nullable disable
namespace RYL_Model_Converter.Model_Viewer
{
  public class GraphicsDeviceControl : Control
  {
    private GraphicsDeviceService graphicsDeviceService;
    private static bool isDesignMode = Assembly.GetExecutingAssembly().Location.Contains("VisualStudio");
    private GraphicsServiceProvider services = new GraphicsServiceProvider();
    private bool _pause = false;
    private string _displayError = (string) null;

    public GraphicsDevice GraphicsDevice => this.graphicsDeviceService.GraphicsDevice;

    public GraphicsServiceProvider Services => this.services;

    protected override void OnCreateControl()
    {
      if (!GraphicsDeviceControl.isDesignMode)
      {
        IntPtr handle = this.Handle;
        Size clientSize = this.ClientSize;
        int width = clientSize.Width;
        clientSize = this.ClientSize;
        int height = clientSize.Height;
        this.graphicsDeviceService = GraphicsDeviceService.AddRef(handle, width, height);
        this.services.AddService<IGraphicsDeviceService>((IGraphicsDeviceService) this.graphicsDeviceService);
        this.Initialize();
      }
      base.OnCreateControl();
    }

    protected override void Dispose(bool disposing)
    {
      if (this.graphicsDeviceService != null)
      {
        this.graphicsDeviceService.Release(disposing);
        this.graphicsDeviceService = (GraphicsDeviceService) null;
      }
      base.Dispose(disposing);
    }

    public bool Pause
    {
      get => this._pause;
      set
      {
        if (value == this._pause || this._displayError != null)
          return;
        this._pause = value;
        if (this._pause)
        {
          this.Unload();
          if (this.graphicsDeviceService == null)
            return;
          ApplicationIdleHandler.Pause = true;
          this.services.Remove<IGraphicsDeviceService>();
          this.graphicsDeviceService.Release(true);
          this.graphicsDeviceService = (GraphicsDeviceService) null;
        }
        else if (!GraphicsDeviceControl.isDesignMode)
        {
          ApplicationIdleHandler.Pause = false;
          IntPtr handle = this.Handle;
          Size clientSize = this.ClientSize;
          int width = clientSize.Width;
          clientSize = this.ClientSize;
          int height = clientSize.Height;
          this.graphicsDeviceService = GraphicsDeviceService.AddRef(handle, width, height);
          this.services.AddService<IGraphicsDeviceService>((IGraphicsDeviceService) this.graphicsDeviceService);
          this.Initialize();
        }
      }
    }

    protected virtual void Unload()
    {
    }

    public string DisplayError
    {
      get => this._displayError;
      set
      {
        if (this._displayError == value)
          return;
        if (value != null)
        {
          this.SetStyle(ControlStyles.DoubleBuffer, true);
          this.Pause = true;
          this._displayError = value;
        }
        else
        {
          this.SetStyle(ControlStyles.DoubleBuffer, false);
          this._displayError = (string) null;
          this.Pause = false;
        }
      }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
      string text = this._displayError ?? this.BeginDraw();
      if (text == null)
      {
        this.Draw();
        this.EndDraw();
      }
      else
        this.PaintUsingSystemDrawing(e.Graphics, text);
    }

    private string BeginDraw()
    {
      if (this.graphicsDeviceService == null)
        return "";
      string str = this.HandleDeviceReset();
      if (!string.IsNullOrEmpty(str))
        return str;
      Viewport viewport = new Viewport();
      viewport.X = 0;
      viewport.Y = 0;
      ref Viewport local1 = ref viewport;
      Size clientSize = this.ClientSize;
      int width = clientSize.Width;
      local1.Width = width;
      ref Viewport local2 = ref viewport;
      clientSize = this.ClientSize;
      int height = clientSize.Height;
      local2.Height = height;
      viewport.MinDepth = 0.0f;
      viewport.MaxDepth = 1f;
      this.GraphicsDevice.Viewport = viewport;
      return (string) null;
    }

    private void EndDraw()
    {
      try
      {
        this.GraphicsDevice.Present();
      }
      catch
      {
      }
    }

    private string HandleDeviceReset()
    {
      bool flag;
      switch (this.GraphicsDevice.GraphicsDeviceStatus)
      {
        case GraphicsDeviceStatus.Lost:
          return "Graphics device lost";
        case GraphicsDeviceStatus.NotReset:
          flag = true;
          break;
        default:
          PresentationParameters presentationParameters = this.GraphicsDevice.PresentationParameters;
          flag = this.ClientSize.Width != presentationParameters.BackBufferWidth || this.ClientSize.Height != presentationParameters.BackBufferHeight;
          break;
      }
      if (flag)
      {
        try
        {
          GraphicsDeviceService graphicsDeviceService = this.graphicsDeviceService;
          Size clientSize = this.ClientSize;
          int width = clientSize.Width;
          clientSize = this.ClientSize;
          int height = clientSize.Height;
          graphicsDeviceService.ResetDevice(width, height);
        }
        catch (Exception ex)
        {
          return "Graphics device reset failed\n\n" + ex?.ToString();
        }
      }
      return (string) null;
    }

    protected virtual void PaintUsingSystemDrawing(System.Drawing.Graphics graphics, string text)
    {
      graphics.Clear(this.BackColor);
      using (Brush brush = (Brush) new SolidBrush(Color.Black))
      {
        using (StringFormat format = new StringFormat())
        {
          format.Alignment = StringAlignment.Center;
          format.LineAlignment = StringAlignment.Center;
          graphics.DrawString(text, this.Font, brush, (RectangleF) this.ClientRectangle, format);
        }
      }
    }

    protected override void OnPaintBackground(PaintEventArgs pevent)
    {
    }

    protected virtual void Initialize()
    {
    }

    protected virtual void Draw()
    {
    }
  }
}
