// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Popup.DimOverlay
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using System;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace RYL_Model_Converter.GUI.Popup
{
  public class DimOverlay : Form
  {
    public DimOverlay()
    {
      this.FormBorderStyle = FormBorderStyle.None;
      this.BackColor = Color.Black;
      this.Opacity = 0.5;
      this.ShowInTaskbar = false;
      this.StartPosition = FormStartPosition.Manual;
    }

    public DimOverlay(Form parent)
      : this()
    {
      this.Size = parent.ClientSize;
      this.Location = parent.PointToScreen(Point.Empty);
      parent.Move += new EventHandler(this.AdjustPosition);
      parent.SizeChanged += new EventHandler(this.AdjustPosition);
    }

    public void AdjustPosition(object sender, EventArgs e)
    {
      Form form = sender as Form;
      this.Location = form.PointToScreen(Point.Empty);
      this.ClientSize = form.ClientSize;
    }
  }
}
