// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Popup.DeleteAnimation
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
  internal class DeleteAnimation : TransparentForm
  {
    private IContainer components = (IContainer) null;
    private Panel panel1;
    private Button btnCancel;
    private Button btnSave;
    private CheckBox chkAllFiles;
    private Label lblWarning;

    public DeleteAnimation(Form parent)
      : base(parent)
    {
      this.InitializeComponent();
    }

    public event Func<DeleteAnimation, bool> Save;

    public bool DeleteAllFiles
    {
      get => this.chkAllFiles.Checked;
      set => this.chkAllFiles.Checked = value;
    }

    public int FileCount { get; set; }

    public new void Show()
    {
      this.lblWarning.Visible = this.FileCount == 0;
      this.chkAllFiles.Visible = this.FileCount != 0;
      this.chkAllFiles.Text = "Delete " + this.FileCount.ToString() + " animation file" + (this.FileCount > 1 ? "s" : "") + " aswell";
      base.Show();
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
      if (this.Save == null || !this.Save(this))
        return;
      this.Close();
    }

    private void btnCancel_Click(object sender, EventArgs e) => this.Close();

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.panel1 = new Panel();
      this.chkAllFiles = new CheckBox();
      this.btnCancel = new Button();
      this.btnSave = new Button();
      this.lblWarning = new Label();
      this.panel1.SuspendLayout();
      this.SuspendLayout();
      this.panel1.BorderStyle = BorderStyle.FixedSingle;
      this.panel1.Controls.Add((Control) this.lblWarning);
      this.panel1.Controls.Add((Control) this.chkAllFiles);
      this.panel1.Controls.Add((Control) this.btnCancel);
      this.panel1.Controls.Add((Control) this.btnSave);
      this.panel1.Dock = DockStyle.Fill;
      this.panel1.Location = new Point(0, 0);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(347, 78);
      this.panel1.TabIndex = 0;
      this.chkAllFiles.AutoSize = true;
      this.chkAllFiles.Location = new Point(45, 11);
      this.chkAllFiles.Name = "chkAllFiles";
      this.chkAllFiles.Size = new Size(171, 17);
      this.chkAllFiles.TabIndex = 14;
      this.chkAllFiles.Text = "Delete all animation files aswell";
      this.chkAllFiles.UseVisualStyleBackColor = true;
      this.btnCancel.DialogResult = DialogResult.Cancel;
      this.btnCancel.Location = new Point(221, 37);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 20);
      this.btnCancel.TabIndex = 13;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
      this.btnSave.Location = new Point(140, 37);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 20);
      this.btnSave.TabIndex = 12;
      this.btnSave.Text = "Ok";
      this.btnSave.UseVisualStyleBackColor = true;
      this.btnSave.Click += new EventHandler(this.btnSave_Click);
      this.lblWarning.AutoSize = true;
      this.lblWarning.Location = new Point(42, 12);
      this.lblWarning.Name = "lblWarning";
      this.lblWarning.Size = new Size(181, 13);
      this.lblWarning.TabIndex = 15;
      this.lblWarning.Text = "Are you sure you want to delete this?";
      this.AcceptButton = (IButtonControl) this.btnSave;
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.CancelButton = (IButtonControl) this.btnCancel;
      this.ClientSize = new Size(347, 78);
      this.Controls.Add((Control) this.panel1);
      this.FormBorderStyle = FormBorderStyle.None;
      this.Name = nameof (DeleteAnimation);
      this.Text = "EditAnimations";
      this.panel1.ResumeLayout(false);
      this.panel1.PerformLayout();
      this.ResumeLayout(false);
    }
  }
}
