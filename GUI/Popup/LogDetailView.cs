// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Popup.LogDetailView
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace RYL_Model_Converter.GUI.Popup
{
  public class LogDetailView : Form
  {
    public static LogDetailView Instance = new LogDetailView();
    private IContainer components = (IContainer) null;
    private TextBox txtInfo;

    public LogDetailView()
    {
      this.InitializeComponent();
      this.Hide();
    }

    public void AddInfo(string info)
    {
      if (this.txtInfo.Text != "")
        this.txtInfo.Text += "\r\n\r\n";
      this.txtInfo.Text += info;
      if (this.Visible)
        return;
      this.Show();
    }

    private void LogDetailView_FormClosing(object sender, FormClosingEventArgs e)
    {
      if (e.CloseReason != CloseReason.UserClosing)
        return;
      this.txtInfo.Clear();
      e.Cancel = true;
      this.Hide();
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (LogDetailView));
      this.txtInfo = new TextBox();
      this.SuspendLayout();
      this.txtInfo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      this.txtInfo.Location = new Point(12, 12);
      this.txtInfo.Multiline = true;
      this.txtInfo.Name = "txtInfo";
      this.txtInfo.ScrollBars = ScrollBars.Both;
      this.txtInfo.Size = new Size(497, 473);
      this.txtInfo.TabIndex = 0;
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(521, 497);
      this.Controls.Add((Control) this.txtInfo);
      this.Icon = (Icon) componentResourceManager.GetObject("$this.Icon");
      this.Name = nameof (LogDetailView);
      this.Text = "Log";
      this.FormClosing += new FormClosingEventHandler(this.LogDetailView_FormClosing);
      this.ResumeLayout(false);
      this.PerformLayout();
    }
  }
}
