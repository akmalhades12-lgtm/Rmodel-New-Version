// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Model_Viewer.GraphicsDeviceService
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework.Graphics;
using System;
using System.Threading;

#nullable disable
namespace RYL_Model_Converter.Model_Viewer
{
  internal class GraphicsDeviceService : IGraphicsDeviceService
  {
    private static GraphicsDeviceService singletonInstance;
    private static int referenceCount;
    private GraphicsDevice graphicsDevice;
    private PresentationParameters parameters;

    private GraphicsDeviceService(IntPtr windowHandle, int width, int height)
    {
      this.parameters = new PresentationParameters();
      this.parameters.BackBufferWidth = Math.Max(width, 1);
      this.parameters.BackBufferHeight = Math.Max(height, 1);
      this.parameters.BackBufferFormat = SurfaceFormat.Color;
      this.parameters.DepthStencilFormat = DepthFormat.Depth24;
      this.parameters.DeviceWindowHandle = windowHandle;
      this.parameters.PresentationInterval = PresentInterval.Immediate;
      this.parameters.IsFullScreen = false;
      this.parameters.MultiSampleCount = 8;
      this.graphicsDevice = new GraphicsDevice(GraphicsAdapter.DefaultAdapter, GraphicsProfile.HiDef, this.parameters);
    }

    public static GraphicsDeviceService AddRef(IntPtr windowHandle, int width, int height)
    {
      if (Interlocked.Increment(ref GraphicsDeviceService.referenceCount) == 1)
        GraphicsDeviceService.singletonInstance = new GraphicsDeviceService(windowHandle, width, height);
      return GraphicsDeviceService.singletonInstance;
    }

    public void Release(bool disposing)
    {
      if (Interlocked.Decrement(ref GraphicsDeviceService.referenceCount) != 0)
        return;
      if (disposing)
      {
        if (this.DeviceDisposing != null)
          this.DeviceDisposing((object) this, EventArgs.Empty);
        this.graphicsDevice.Dispose();
      }
      this.graphicsDevice = (GraphicsDevice) null;
    }

    public void ResetDevice(int width, int height)
    {
      if (this.DeviceResetting != null)
        this.DeviceResetting((object) this, EventArgs.Empty);
      this.parameters.BackBufferWidth = width;
      this.parameters.BackBufferHeight = height;
      this.graphicsDevice.Reset(this.parameters);
      if (this.DeviceReset == null)
        return;
      this.DeviceReset((object) this, EventArgs.Empty);
    }

    public GraphicsDevice GraphicsDevice => this.graphicsDevice;

    public event EventHandler<EventArgs> DeviceCreated;

    public event EventHandler<EventArgs> DeviceDisposing;

    public event EventHandler<EventArgs> DeviceReset;

    public event EventHandler<EventArgs> DeviceResetting;
  }
}
