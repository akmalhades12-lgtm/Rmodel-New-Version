// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Popup.NewAttachmentSet
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using RYL_Model_Converter.Entity.FileTypes;
using RYL_Model_Converter.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

#nullable disable
namespace RYL_Model_Converter.GUI.Popup
{
  internal class NewAttachmentSet : TransparentForm
  {
    private bool typeComboLocked = false;
    private bool typeNumLocked = false;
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
    private Label label2;
    private TextBox txtName;
    private Label label1;
    private NumericUpDown numType;
    private Label label6;
    private ComboBox cmbType;

    public NewAttachmentSet(Form parent)
      : base(parent)
    {
      this.InitializeComponent();
      this.LoadTypes();
    }

    public event Func<NewAttachmentSet, bool> Save;

    public AttachmentSet Changing { get; set; }

    public string ModelName { get; set; }

    public string AttachmentsFolder { get; set; }

    public string TextureFolder { get; set; }

    public string SetName
    {
      get => this.txtName.Text.Trim();
      set => this.txtName.Text = value;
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

    public int SetType
    {
      get => (int) this.numType.Value;
      set
      {
        this.numType.Value = (Decimal) value;
        this.cmbType.SelectedIndex = this.cmbType.Items.Count > value ? value : -1;
      }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
      if (this.Save == null || !this.Save(this))
        return;
      this.Close();
    }

    private void btnCancel_Click(object sender, EventArgs e) => this.Close();

    private void LoadTypes()
    {
      this.cmbType.Items.Clear();
      foreach (KeyValuePair<int, string> type in AttachmentTypes.Types)
        this.cmbType.Items.Add((object) type.Value);
    }

    public void Select(string name, string mesh, string tex, string bump, int type)
    {
      this.SetName = name;
      this.SetMeshName = mesh;
      this.SetTexName = tex;
      this.SetBumpName = bump;
      this.SetType = type;
      this.CheckAllFileFields();
    }

    private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
    {
      this.typeNumLocked = true;
      if (!this.typeComboLocked)
        this.numType.Value = (Decimal) this.cmbType.SelectedIndex;
      this.typeNumLocked = false;
    }

    private void numType_ValueChanged(object sender, EventArgs e)
    {
      int num = (int) this.numType.Value;
      this.typeComboLocked = true;
      if (!this.typeNumLocked)
        this.cmbType.SelectedIndex = this.cmbType.Items.Count > num ? num : -1;
      this.typeComboLocked = false;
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
        bool flag = File.Exists(Path.Combine(texture ? this.TextureFolder : this.AttachmentsFolder, box.Text.Trim()));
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
      this.numType = new NumericUpDown();
      this.label6 = new Label();
      this.cmbType = new ComboBox();
      this.txtBumpmap = new TextBox();
      this.label5 = new Label();
      this.txtTexture = new TextBox();
      this.label4 = new Label();
      this.txtMesh = new TextBox();
      this.label3 = new Label();
      this.label2 = new Label();
      this.txtName = new TextBox();
      this.label1 = new Label();
      this.btnCancel = new Button();
      this.btnSave = new Button();
      this.panel1.SuspendLayout();
      this.numType.BeginInit();
      this.SuspendLayout();
      this.panel1.BorderStyle = BorderStyle.FixedSingle;
      this.panel1.Controls.Add((Control) this.numType);
      this.panel1.Controls.Add((Control) this.label6);
      this.panel1.Controls.Add((Control) this.cmbType);
      this.panel1.Controls.Add((Control) this.txtBumpmap);
      this.panel1.Controls.Add((Control) this.label5);
      this.panel1.Controls.Add((Control) this.txtTexture);
      this.panel1.Controls.Add((Control) this.label4);
      this.panel1.Controls.Add((Control) this.txtMesh);
      this.panel1.Controls.Add((Control) this.label3);
      this.panel1.Controls.Add((Control) this.label2);
      this.panel1.Controls.Add((Control) this.txtName);
      this.panel1.Controls.Add((Control) this.label1);
      this.panel1.Controls.Add((Control) this.btnCancel);
      this.panel1.Controls.Add((Control) this.btnSave);
      this.panel1.Dock = DockStyle.Fill;
      this.panel1.Location = new Point(0, 0);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(349, 238);
      this.panel1.TabIndex = 0;
      this.numType.Location = new Point(268, 47);
      this.numType.Name = "numType";
      this.numType.Size = new Size(34, 20);
      this.numType.TabIndex = 5;
      this.numType.ValueChanged += new EventHandler(this.numType_ValueChanged);
      this.label6.AutoSize = true;
      this.label6.Location = new Point(209, 49);
      this.label6.Name = "label6";
      this.label6.Size = new Size(53, 13);
      this.label6.TabIndex = 4;
      this.label6.Text = "or custom";
      this.cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
      this.cmbType.FormattingEnabled = true;
      this.cmbType.Location = new Point(93, 46);
      this.cmbType.Name = "cmbType";
      this.cmbType.Size = new Size(110, 21);
      this.cmbType.TabIndex = 3;
      this.cmbType.SelectedIndexChanged += new EventHandler(this.cmbType_SelectedIndexChanged);
      this.txtBumpmap.Location = new Point(93, 124);
      this.txtBumpmap.Name = "txtBumpmap";
      this.txtBumpmap.Size = new Size(209, 20);
      this.txtBumpmap.TabIndex = 11;
      this.txtBumpmap.TextChanged += new EventHandler(this.txtBumpmap_TextChanged);
      this.label5.AutoSize = true;
      this.label5.Location = new Point(35, (int) sbyte.MaxValue);
      this.label5.Name = "label5";
      this.label5.Size = new Size(54, 13);
      this.label5.TabIndex = 10;
      this.label5.Text = "Bumpmap";
      this.txtTexture.Location = new Point(93, 98);
      this.txtTexture.Name = "txtTexture";
      this.txtTexture.Size = new Size(209, 20);
      this.txtTexture.TabIndex = 9;
      this.txtTexture.TextChanged += new EventHandler(this.txtTexture_TextChanged);
      this.label4.AutoSize = true;
      this.label4.Location = new Point(35, 101);
      this.label4.Name = "label4";
      this.label4.Size = new Size(43, 13);
      this.label4.TabIndex = 8;
      this.label4.Text = "Texture";
      this.txtMesh.Location = new Point(93, 72);
      this.txtMesh.Name = "txtMesh";
      this.txtMesh.Size = new Size(209, 20);
      this.txtMesh.TabIndex = 7;
      this.txtMesh.TextChanged += new EventHandler(this.txtMesh_TextChanged);
      this.label3.AutoSize = true;
      this.label3.Location = new Point(35, 75);
      this.label3.Name = "label3";
      this.label3.Size = new Size(33, 13);
      this.label3.TabIndex = 6;
      this.label3.Text = "Mesh";
      this.label2.AutoSize = true;
      this.label2.Location = new Point(35, 49);
      this.label2.Name = "label2";
      this.label2.Size = new Size(31, 13);
      this.label2.TabIndex = 2;
      this.label2.Text = "Type";
      this.txtName.Location = new Point(93, 20);
      this.txtName.Name = "txtName";
      this.txtName.Size = new Size(209, 20);
      this.txtName.TabIndex = 1;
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
      this.btnCancel.TabIndex = 13;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
      this.btnSave.Location = new Point(146, 189);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 20);
      this.btnSave.TabIndex = 12;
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
      this.Name = nameof (NewAttachmentSet);
      this.Text = "EditAnimations";
      this.panel1.ResumeLayout(false);
      this.panel1.PerformLayout();
      this.numType.EndInit();
      this.ResumeLayout(false);
    }
  }
}
