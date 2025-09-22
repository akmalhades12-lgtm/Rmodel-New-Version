// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Popup.ChangeOutfitset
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
  internal class ChangeOutfitset : TransparentForm
  {
    private IContainer components = (IContainer) null;
    private Panel panel1;
    private Button btnCancel;
    private Button btnSave;
    private Label label1;
    private TextBox txtFilename;
    private TextBox txtLinkType;
    private ComboBox cmbLink;
    private Label label2;

    public ChangeOutfitset(Form parent)
      : base(parent)
    {
      this.InitializeComponent();
    }

    public event Func<ChangeOutfitset, bool> Save;

    public string ChangeName
    {
      get => this.txtFilename.Text;
      set => this.txtFilename.Text = value;
    }

    public string ChangeLink
    {
      get => this.cmbLink.SelectedIndex == 0 ? (string) null : (string) this.cmbLink.SelectedItem;
      set => this.cmbLink.SelectedItem = value == null ? (object) "" : (object) value;
    }

    public string ChangeLinkType
    {
      get
      {
        return string.IsNullOrWhiteSpace(this.txtLinkType.Text) ? (string) null : this.txtLinkType.Text;
      }
      set => this.txtLinkType.Text = value;
    }

    public void LoadSetsFromGCMDS(GCMDS gcmds)
    {
      this.cmbLink.Items.Clear();
      this.cmbLink.Items.Add((object) "");
      foreach (OutfitSet outfitSet in gcmds.OutfitSets)
        this.cmbLink.Items.Add((object) outfitSet.Name);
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
      this.txtLinkType = new TextBox();
      this.cmbLink = new ComboBox();
      this.label2 = new Label();
      this.panel1.SuspendLayout();
      this.SuspendLayout();
      this.panel1.BorderStyle = BorderStyle.FixedSingle;
      this.panel1.Controls.Add((Control) this.txtLinkType);
      this.panel1.Controls.Add((Control) this.cmbLink);
      this.panel1.Controls.Add((Control) this.label2);
      this.panel1.Controls.Add((Control) this.btnCancel);
      this.panel1.Controls.Add((Control) this.btnSave);
      this.panel1.Controls.Add((Control) this.label1);
      this.panel1.Controls.Add((Control) this.txtFilename);
      this.panel1.Dock = DockStyle.Fill;
      this.panel1.Location = new Point(0, 0);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(347, 136);
      this.panel1.TabIndex = 0;
      this.btnCancel.DialogResult = DialogResult.Cancel;
      this.btnCancel.Location = new Point(230, 80);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 20);
      this.btnCancel.TabIndex = 6;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
      this.btnSave.Location = new Point(149, 80);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 20);
      this.btnSave.TabIndex = 5;
      this.btnSave.Text = "Save";
      this.btnSave.UseVisualStyleBackColor = true;
      this.btnSave.Click += new EventHandler(this.btnSave_Click);
      this.label1.AutoSize = true;
      this.label1.Location = new Point(41, 14);
      this.label1.Name = "label1";
      this.label1.Size = new Size(35, 13);
      this.label1.TabIndex = 0;
      this.label1.Text = "Name";
      this.txtFilename.Location = new Point(96, 11);
      this.txtFilename.Name = "txtFilename";
      this.txtFilename.Size = new Size(209, 20);
      this.txtFilename.TabIndex = 1;
      this.txtLinkType.Location = new Point(223, 37);
      this.txtLinkType.Name = "txtLinkType";
      this.txtLinkType.Size = new Size(82, 20);
      this.txtLinkType.TabIndex = 4;
      this.cmbLink.DropDownStyle = ComboBoxStyle.DropDownList;
      this.cmbLink.FormattingEnabled = true;
      this.cmbLink.Location = new Point(96, 37);
      this.cmbLink.Name = "cmbLink";
      this.cmbLink.Size = new Size(121, 21);
      this.cmbLink.TabIndex = 3;
      this.label2.AutoSize = true;
      this.label2.Location = new Point(41, 40);
      this.label2.Name = "label2";
      this.label2.Size = new Size(27, 13);
      this.label2.TabIndex = 2;
      this.label2.Text = "Link";
      this.AcceptButton = (IButtonControl) this.btnSave;
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.CancelButton = (IButtonControl) this.btnCancel;
      this.ClientSize = new Size(347, 136);
      this.Controls.Add((Control) this.panel1);
      this.FormBorderStyle = FormBorderStyle.None;
      this.Name = nameof (ChangeOutfitset);
      this.Text = "EditAnimations";
      this.panel1.ResumeLayout(false);
      this.panel1.PerformLayout();
      this.ResumeLayout(false);
    }
  }
}
