// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Popup.NewOutfit
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using RYL_Model_Converter.Entity.FileTypes;
using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

#nullable disable
namespace RYL_Model_Converter.GUI.Popup
{
  internal class NewOutfit : TransparentForm
  {
    private bool nameComboLock = false;
    private bool nameTextLock = false;
    private IContainer components = (IContainer) null;
    private Panel panel1;
    private Button btnCancel;
    private Button btnSave;
    private TextBox txtBumpmap;
    private Label label5;
    private TextBox txtTexture;
    private Label label4;
    private TextBox txtMesh;
    private Label label3;
    private TextBox txtName;
    private Label label1;
    private Label label6;
    private ComboBox cmbName;
    private TextBox txtLinkType;
    private ComboBox cmbLink;
    private Label label2;

    public NewOutfit(Form parent)
      : base(parent)
    {
      this.InitializeComponent();
    }

    public event Func<NewOutfit, bool> Save;

    public OutfitSetItem Changing { get; set; }

    public string MeshFolder { get; set; }

    public string TextureFolder { get; set; }

    public string SetName
    {
      get
      {
        return this.cmbName.SelectedIndex >= 0 ? (string) this.cmbName.SelectedItem : this.txtName.Text.Trim();
      }
      set => this.cmbName.SelectedItem = (object) value;
    }

    public string SetMeshName
    {
      get => this.txtMesh.Text.Trim();
      set => this.txtMesh.Text = value;
    }

    public string SetTexName
    {
      get => this.txtTexture.Text.Trim();
      set => this.txtTexture.Text = value;
    }

    public string SetBumpName
    {
      get => this.txtBumpmap.Text.Trim();
      set => this.txtBumpmap.Text = value;
    }

    public string SetLink
    {
      get => this.cmbLink.SelectedIndex == 0 ? (string) null : (string) this.cmbLink.SelectedItem;
      set => this.cmbLink.SelectedItem = value == null ? (object) "" : (object) value;
    }

    public string SetLinkType
    {
      get
      {
        return string.IsNullOrWhiteSpace(this.txtLinkType.Text) ? (string) null : this.txtLinkType.Text.Trim();
      }
      set => this.txtLinkType.Text = value;
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
      if (this.Save == null || !this.Save(this))
        return;
      this.Close();
    }

    private void btnCancel_Click(object sender, EventArgs e) => this.Close();

    public void LoadSetsFromGCMDS(GCMDS gcmds)
    {
      this.cmbName.Items.Clear();
      this.cmbLink.Items.Clear();
      this.cmbLink.Items.Add((object) "");
      foreach (OutfitSet outfitSet in gcmds.OutfitSets)
      {
        this.cmbName.Items.Add((object) outfitSet.Name);
        this.cmbLink.Items.Add((object) outfitSet.Name);
      }
    }

    public void Select(
      string name,
      string mesh,
      string tex,
      string bump,
      string link,
      string linkType)
    {
      this.SetName = name;
      this.SetMeshName = mesh;
      this.SetTexName = tex;
      this.SetBumpName = bump;
      this.SetLink = link;
      this.SetLinkType = linkType;
      this.CheckAllFileFields();
    }

    private void cmbName_SelectedIndexChanged(object sender, EventArgs e)
    {
      this.nameTextLock = true;
      if (!this.nameComboLock)
        this.txtName.Text = (string) null;
      this.nameTextLock = false;
    }

    private void txtName_TextChanged(object sender, EventArgs e)
    {
      this.nameComboLock = true;
      if (!this.nameTextLock)
      {
        if (this.cmbName.Items.OfType<string>().Any<string>((Func<string, bool>) (x => x.ToLower() == this.txtName.Text.ToLower().Trim())))
          this.cmbName.SelectedItem = (object) this.cmbName.Items.OfType<string>().Single<string>((Func<string, bool>) (x => x.ToLower() == this.txtName.Text.ToLower().Trim()));
        else
          this.cmbName.SelectedIndex = -1;
      }
      this.nameComboLock = false;
    }

    private void txtMesh_TextChanged(object sender, EventArgs e)
    {
      this.CheckFileField(this.txtMesh, true);
    }

    private void txtTexture_TextChanged(object sender, EventArgs e)
    {
      this.CheckFileField(this.txtTexture, true, true);
    }

    private void txtBumpmap_TextChanged(object sender, EventArgs e)
    {
      this.CheckFileField(this.txtBumpmap, texture: true);
    }

    private void CheckAllFileFields()
    {
      this.CheckFileField(this.txtMesh, true);
      this.CheckFileField(this.txtTexture, true, true);
      this.CheckFileField(this.txtBumpmap, texture: true);
    }

    private void CheckFileField(TextBox box, bool noNull = false, bool texture = false)
    {
      if (string.IsNullOrEmpty(box.Text))
      {
        if (noNull)
          box.BackColor = Color.LightPink;
        else
          box.BackColor = SystemColors.Window;
      }
      else
      {
        bool flag = File.Exists(Path.Combine(texture ? this.TextureFolder : this.MeshFolder, box.Text.Trim()));
        if (flag && box.BackColor != Color.LightYellow)
          box.BackColor = Color.LightYellow;
        else if (!flag && box.BackColor != SystemColors.Window)
          box.BackColor = SystemColors.Window;
      }
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.panel1 = new Panel();
      this.txtLinkType = new TextBox();
      this.cmbLink = new ComboBox();
      this.label2 = new Label();
      this.label6 = new Label();
      this.cmbName = new ComboBox();
      this.txtBumpmap = new TextBox();
      this.label5 = new Label();
      this.txtTexture = new TextBox();
      this.label4 = new Label();
      this.txtMesh = new TextBox();
      this.label3 = new Label();
      this.txtName = new TextBox();
      this.label1 = new Label();
      this.btnCancel = new Button();
      this.btnSave = new Button();
      this.panel1.SuspendLayout();
      this.SuspendLayout();
      this.panel1.BorderStyle = BorderStyle.FixedSingle;
      this.panel1.Controls.Add((Control) this.txtLinkType);
      this.panel1.Controls.Add((Control) this.cmbLink);
      this.panel1.Controls.Add((Control) this.label2);
      this.panel1.Controls.Add((Control) this.label6);
      this.panel1.Controls.Add((Control) this.cmbName);
      this.panel1.Controls.Add((Control) this.txtBumpmap);
      this.panel1.Controls.Add((Control) this.label5);
      this.panel1.Controls.Add((Control) this.txtTexture);
      this.panel1.Controls.Add((Control) this.label4);
      this.panel1.Controls.Add((Control) this.txtMesh);
      this.panel1.Controls.Add((Control) this.label3);
      this.panel1.Controls.Add((Control) this.txtName);
      this.panel1.Controls.Add((Control) this.label1);
      this.panel1.Controls.Add((Control) this.btnCancel);
      this.panel1.Controls.Add((Control) this.btnSave);
      this.panel1.Dock = DockStyle.Fill;
      this.panel1.Location = new Point(0, 0);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(349, 238);
      this.panel1.TabIndex = 0;
      this.txtLinkType.Location = new Point(220, 72);
      this.txtLinkType.Name = "txtLinkType";
      this.txtLinkType.Size = new Size(82, 20);
      this.txtLinkType.TabIndex = 6;
      this.cmbLink.DropDownStyle = ComboBoxStyle.DropDownList;
      this.cmbLink.FormattingEnabled = true;
      this.cmbLink.Location = new Point(93, 72);
      this.cmbLink.Name = "cmbLink";
      this.cmbLink.Size = new Size(121, 21);
      this.cmbLink.TabIndex = 5;
      this.label2.AutoSize = true;
      this.label2.Location = new Point(35, 75);
      this.label2.Name = "label2";
      this.label2.Size = new Size(27, 13);
      this.label2.TabIndex = 4;
      this.label2.Text = "Link";
      this.label6.AutoSize = true;
      this.label6.Location = new Point(90, 49);
      this.label6.Name = "label6";
      this.label6.Size = new Size(53, 13);
      this.label6.TabIndex = 2;
      this.label6.Text = "or custom";
      this.cmbName.DropDownStyle = ComboBoxStyle.DropDownList;
      this.cmbName.FormattingEnabled = true;
      this.cmbName.Location = new Point(93, 20);
      this.cmbName.Name = "cmbName";
      this.cmbName.Size = new Size(209, 21);
      this.cmbName.TabIndex = 1;
      this.cmbName.SelectedIndexChanged += new EventHandler(this.cmbName_SelectedIndexChanged);
      this.txtBumpmap.Location = new Point(93, 154);
      this.txtBumpmap.Name = "txtBumpmap";
      this.txtBumpmap.Size = new Size(209, 20);
      this.txtBumpmap.TabIndex = 12;
      this.txtBumpmap.TextChanged += new EventHandler(this.txtBumpmap_TextChanged);
      this.label5.AutoSize = true;
      this.label5.Location = new Point(35, 157);
      this.label5.Name = "label5";
      this.label5.Size = new Size(54, 13);
      this.label5.TabIndex = 11;
      this.label5.Text = "Bumpmap";
      this.txtTexture.Location = new Point(93, 128);
      this.txtTexture.Name = "txtTexture";
      this.txtTexture.Size = new Size(209, 20);
      this.txtTexture.TabIndex = 10;
      this.txtTexture.TextChanged += new EventHandler(this.txtTexture_TextChanged);
      this.label4.AutoSize = true;
      this.label4.Location = new Point(35, 131);
      this.label4.Name = "label4";
      this.label4.Size = new Size(43, 13);
      this.label4.TabIndex = 9;
      this.label4.Text = "Texture";
      this.txtMesh.Location = new Point(93, 102);
      this.txtMesh.Name = "txtMesh";
      this.txtMesh.Size = new Size(209, 20);
      this.txtMesh.TabIndex = 8;
      this.txtMesh.TextChanged += new EventHandler(this.txtMesh_TextChanged);
      this.label3.AutoSize = true;
      this.label3.Location = new Point(35, 105);
      this.label3.Name = "label3";
      this.label3.Size = new Size(33, 13);
      this.label3.TabIndex = 7;
      this.label3.Text = "Mesh";
      this.txtName.Location = new Point(149, 46);
      this.txtName.Name = "txtName";
      this.txtName.Size = new Size(153, 20);
      this.txtName.TabIndex = 3;
      this.txtName.TextChanged += new EventHandler(this.txtName_TextChanged);
      this.label1.AutoSize = true;
      this.label1.Location = new Point(35, 23);
      this.label1.Name = "label1";
      this.label1.Size = new Size(52, 13);
      this.label1.TabIndex = 0;
      this.label1.Text = "Set name";
      this.btnCancel.DialogResult = DialogResult.Cancel;
      this.btnCancel.Location = new Point(227, 189);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 20);
      this.btnCancel.TabIndex = 14;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
      this.btnSave.Location = new Point(146, 189);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 20);
      this.btnSave.TabIndex = 13;
      this.btnSave.Text = "Save";
      this.btnSave.UseVisualStyleBackColor = true;
      this.btnSave.Click += new EventHandler(this.btnSave_Click);
      this.AcceptButton = (IButtonControl) this.btnSave;
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.CancelButton = (IButtonControl) this.btnCancel;
      this.ClientSize = new Size(349, 238);
      this.Controls.Add((Control) this.panel1);
      this.FormBorderStyle = FormBorderStyle.None;
      this.Name = nameof (NewOutfit);
      this.Text = "EditAnimations";
      this.panel1.ResumeLayout(false);
      this.panel1.PerformLayout();
      this.ResumeLayout(false);
    }
  }
}
