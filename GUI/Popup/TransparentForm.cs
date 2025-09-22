// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Popup.TransparentForm
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace RYL_Model_Converter.GUI.Popup
{
  public class TransparentForm : Form
  {
    private DimOverlay overlay;
    private Form ParentForm2;
    private IContainer components = (IContainer) null;

    public TransparentForm(Form parent)
    {
      this.ParentForm2 = parent;
      this.InitializeComponent();
      this.overlay = new DimOverlay(parent);
      this.overlay.MouseDown += new MouseEventHandler(this.overlay_MouseDown);
      this.overlay.Click += new EventHandler(this.overlay_Click);
      this.ShowInTaskbar = false;
      this.StartPosition = FormStartPosition.Manual;
      parent.Move += new EventHandler(this.AdjustPosition);
      parent.SizeChanged += new EventHandler(this.AdjustPosition);
      this.AdjustPosition((object) null, (EventArgs) null);
    }

    public TransparentForm()
    {
      this.InitializeComponent();
      this.ShowInTaskbar = false;
    }

    private void overlay_MouseDown(object sender, MouseEventArgs e) => this.BringToFront();

    private void overlay_Click(object sender, EventArgs e) => this.BringToFront();

    protected override void OnShown(EventArgs e)
    {
      base.OnShown(e);
      this.AdjustPosition((object) null, (EventArgs) null);
    }

    public new void Show()
    {
      this.overlay.Show((IWin32Window) this.ParentForm2);
      base.Show((IWin32Window) this.ParentForm2);
    }

    public new void Show(IWin32Window parent)
    {
      this.overlay.Show(parent);
      base.Show(parent);
    }

    private void AdjustPosition(object sender, EventArgs e)
    {
      if (this.ParentForm2 == null)
        return;
      this.Location = this.ParentForm2.PointToScreen(this.ParentPosition(this.ParentForm2));
      this.overlay.AdjustPosition((object) this.ParentForm2, (EventArgs) null);
    }

    private Point ParentPosition(Form parent)
    {
      Size clientSize = parent.ClientSize;
      int width1 = clientSize.Width;
      clientSize = this.ClientSize;
      int width2 = clientSize.Width;
      int x = (width1 - width2) / 2;
      clientSize = parent.ClientSize;
      int height1 = clientSize.Height;
      clientSize = this.ClientSize;
      int height2 = clientSize.Height;
      int y = (height1 - height2) / 2;
      return new Point(x, y);
    }

    protected override void Dispose(bool disposing)
    {
      this.overlay.Close();
      this.overlay.Dispose();
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.components = (IContainer) new System.ComponentModel.Container();
      this.AutoScaleMode = AutoScaleMode.Font;
      this.Text = nameof (TransparentForm);
    }
  }
}
