// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Tabs.BaseTab
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using System.Windows.Forms;

#nullable disable
namespace RYL_Model_Converter.GUI.Tabs
{
  public class BaseTab : UserControl
  {
    public virtual void AttachToConverter(Converter c) => this.Base = c;

    public virtual void UpdateRylFolder()
    {
    }

    public virtual void UpdateStudioImportFolder()
    {
    }

    public virtual void UpdateStudioExportFolder()
    {
    }

    public virtual void ConfigLoaded()
    {
    }

    public virtual void SwitchedTo()
    {
    }

    protected Converter Base { get; private set; }
  }
}
