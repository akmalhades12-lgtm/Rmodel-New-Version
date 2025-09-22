// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Model_Viewer.GraphicsServiceProvider
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using System;
using System.Collections.Generic;

#nullable disable
namespace RYL_Model_Converter.Model_Viewer
{
  public class GraphicsServiceProvider : IServiceProvider
  {
    private Dictionary<Type, object> services = new Dictionary<Type, object>();

    public void AddService<T>(T service) => this.services.Add(typeof (T), (object) service);

    public void Remove<T>() => this.services.Remove(typeof (T));

    public object GetService(Type serviceType)
    {
      object service;
      this.services.TryGetValue(serviceType, out service);
      return service;
    }
  }
}
