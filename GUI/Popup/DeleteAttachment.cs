// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Popup.DeleteAttachment
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using RYL_Model_Converter.Entity.FileTypes;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace RYL_Model_Converter.GUI.Popup
{
  internal class DeleteAttachment : TransparentForm
  {
    private IContainer components = (IContainer) null;
    private Panel panel1;
    private Button btnCancel;
    private Button btnSave;
    private CheckBox chkMesh;
    private Label lblWarning;
    private CheckBox chkBumpmap;
    private CheckBox chkTexture;

    public DeleteAttachment(Form parent)
      : base(parent)
    {
      this.InitializeComponent();
    }

    public event Func<DeleteAttachment, bool> Save;

    public AttachmentSet Set { get; set; }

    public bool DelMesh => this.chkMesh.Checked;

    public bool DelTexture => this.chkTexture.Checked;

    public bool DelBumpmap => this.chkBumpmap.Checked;

    public bool MeshAvailable
    {
      set => this.chkMesh.Enabled = value;
    }

    public bool TextureAvailable
    {
      set => this.chkTexture.Enabled = value;
    }

    public bool BumpmapAvailable
    {
      set => this.chkBumpmap.Enabled = value;
    }

    public new void Show() => base.Show();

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
      this.lblWarning = new Label();
      this.chkMesh = new CheckBox();
      this.btnCancel = new Button();
      this.btnSave = new Button();
      this.chkTexture = new CheckBox();
      this.chkBumpmap = new CheckBox();
      this.panel1.SuspendLayout();
      this.SuspendLayout();
      this.panel1.BorderStyle = BorderStyle.FixedSingle;
      this.panel1.Controls.Add((Control) this.chkBumpmap);
      this.panel1.Controls.Add((Control) this.chkTexture);
      this.panel1.Controls.Add((Control) this.lblWarning);
      this.panel1.Controls.Add((Control) this.chkMesh);
      this.panel1.Controls.Add((Control) this.btnCancel);
      this.panel1.Controls.Add((Control) this.btnSave);
      this.panel1.Dock = DockStyle.Fill;
      this.panel1.Location = new Point(0, 0);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(354, 192);
      this.panel1.TabIndex = 0;
      this.lblWarning.AutoSize = true;
      this.lblWarning.Location = new Point(82, 17);
      this.lblWarning.Name = "lblWarning";
      this.lblWarning.Size = new Size(181, 13);
      this.lblWarning.TabIndex = 15;
      this.lblWarning.Text = "Are you sure you want to delete this?";
      this.chkMesh.AutoSize = true;
      this.chkMesh.Location = new Point(133, 49);
      this.chkMesh.Name = "chkMesh";
      this.chkMesh.Size = new Size(135, 17);
      this.chkMesh.TabIndex = 14;
      this.chkMesh.Text = "Delete the mesh aswell";
      this.chkMesh.UseVisualStyleBackColor = true;
      this.btnCancel.DialogResult = DialogResult.Cancel;
      this.btnCancel.Location = new Point(229, 139);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 20);
      this.btnCancel.TabIndex = 13;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
      this.btnSave.Location = new Point(148, 139);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 20);
      this.btnSave.TabIndex = 12;
      this.btnSave.Text = "Ok";
      this.btnSave.UseVisualStyleBackColor = true;
      this.btnSave.Click += new EventHandler(this.btnSave_Click);
      this.chkTexture.AutoSize = true;
      this.chkTexture.Location = new Point(133, 72);
      this.chkTexture.Name = "chkTexture";
      this.chkTexture.Size = new Size(142, 17);
      this.chkTexture.TabIndex = 16;
      this.chkTexture.Text = "Delete the texture aswell";
      this.chkTexture.UseVisualStyleBackColor = true;
      this.chkBumpmap.AutoSize = true;
      this.chkBumpmap.Location = new Point(133, 95);
      this.chkBumpmap.Name = "chkBumpmap";
      this.chkBumpmap.Size = new Size(156, 17);
      this.chkBumpmap.TabIndex = 17;
      this.chkBumpmap.Text = "Delete the bumpmap aswell";
      this.chkBumpmap.UseVisualStyleBackColor = true;
      this.AcceptButton = (IButtonControl) this.btnSave;
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.CancelButton = (IButtonControl) this.btnCancel;
      this.ClientSize = new Size(354, 192);
      this.Controls.Add((Control) this.panel1);
      this.FormBorderStyle = FormBorderStyle.None;
      this.Name = nameof (DeleteAttachment);
      this.Text = "EditAnimations";
      this.panel1.ResumeLayout(false);
      this.panel1.PerformLayout();
      this.ResumeLayout(false);
    }
  }
}
