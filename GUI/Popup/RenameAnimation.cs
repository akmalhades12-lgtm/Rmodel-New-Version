// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Popup.RenameAnimation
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
  internal class RenameAnimation : TransparentForm
  {
    private IContainer components = (IContainer) null;
    private Panel panel1;
    private Button btnCancel;
    private Button btnSave;
    private Label label1;
    private TextBox txtFilename;

    public RenameAnimation(Form parent)
      : base(parent)
    {
      this.InitializeComponent();
    }

    public event Func<RenameAnimation, bool> Save;

    public string ChangeName
    {
      get => this.txtFilename.Text;
      set => this.txtFilename.Text = value;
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
      this.btnCancel = new Button();
      this.btnSave = new Button();
      this.label1 = new Label();
      this.txtFilename = new TextBox();
      this.panel1.SuspendLayout();
      this.SuspendLayout();
      this.panel1.BorderStyle = BorderStyle.FixedSingle;
      this.panel1.Controls.Add((Control) this.btnCancel);
      this.panel1.Controls.Add((Control) this.btnSave);
      this.panel1.Controls.Add((Control) this.label1);
      this.panel1.Controls.Add((Control) this.txtFilename);
      this.panel1.Dock = DockStyle.Fill;
      this.panel1.Location = new Point(0, 0);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(347, 78);
      this.panel1.TabIndex = 0;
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
      this.btnSave.Text = "Save";
      this.btnSave.UseVisualStyleBackColor = true;
      this.btnSave.Click += new EventHandler(this.btnSave_Click);
      this.label1.AutoSize = true;
      this.label1.Location = new Point(41, 14);
      this.label1.Name = "label1";
      this.label1.Size = new Size(35, 13);
      this.label1.TabIndex = 8;
      this.label1.Text = "Name";
      this.txtFilename.Location = new Point(96, 11);
      this.txtFilename.Name = "txtFilename";
      this.txtFilename.Size = new Size(200, 20);
      this.txtFilename.TabIndex = 9;
      this.AcceptButton = (IButtonControl) this.btnSave;
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.CancelButton = (IButtonControl) this.btnCancel;
      this.ClientSize = new Size(347, 78);
      this.Controls.Add((Control) this.panel1);
      this.FormBorderStyle = FormBorderStyle.None;
      this.Name = nameof (RenameAnimation);
      this.Text = "EditAnimations";
      this.panel1.ResumeLayout(false);
      this.panel1.PerformLayout();
      this.ResumeLayout(false);
    }
  }
}
