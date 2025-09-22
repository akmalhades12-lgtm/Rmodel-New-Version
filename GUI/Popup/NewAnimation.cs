// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Popup.NewAnimation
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
using System.Linq;
using System.Windows.Forms;

#nullable disable
namespace RYL_Model_Converter.GUI.Popup
{
  internal class NewAnimation : TransparentForm
  {
    private const string MotionSplitter = "-----------";
    private List<string> _motions = new List<string>();
    private IContainer components = (IContainer) null;
    private Panel panel1;
    private Button btnCancel;
    private Button btnSave;
    private Label label2;
    private NumericUpDown nmChance;
    private Label label1;
    private TextBox txtFilename;
    private Label label5;
    private TextBox txtSheet;
    private Label label6;
    private ComboBox cmbSheet;
    private Label label4;
    private TextBox txtMotion;
    private Label label3;
    private ComboBox cmbMotion;

    public NewAnimation(Form parent)
      : base(parent)
    {
      this.InitializeComponent();
    }

    public event Func<NewAnimation, bool> Save;

    public MSAnimation Changing { get; set; }

    public string ModelName { get; set; }

    public string AnimationsFolder { get; set; }

    public string SelectedSheet
    {
      get
      {
        return this.cmbSheet.SelectedIndex >= 0 ? (this.cmbSheet.SelectedItem as MotionSheet).ToString() : this.txtSheet.Text;
      }
    }

    public string SelectedMotion
    {
      get
      {
        return this.cmbMotion.SelectedIndex >= 0 ? this.cmbMotion.SelectedItem as string : this.txtMotion.Text;
      }
    }

    public string SelectedFilename => this.txtFilename.Text;

    public int SelectedChance => (int) this.nmChance.Value;

    public void LoadModel(GCMDS model)
    {
      this.cmbSheet.Items.Clear();
      this.cmbMotion.Items.Clear();
      this.txtMotion.Clear();
      this.txtSheet.Clear();
      this.txtFilename.Clear();
      this.nmChance.Value = -1M;
      if (model == null)
        return;
      this.LoadSubSheets((IEnumerable<MotionSheet>) model.MotionSheets);
      this._motions.Sort();
      foreach (object motion in this._motions)
        this.cmbMotion.Items.Add(motion);
      this.cmbMotion.Items.Add((object) "-----------");
      List<string> stringList = new List<string>((IEnumerable<string>) MotionTypes.Motions);
      stringList.Sort();
      foreach (string str in stringList)
      {
        string motion = str;
        if (!this._motions.Any<string>((Func<string, bool>) (x => x.ToLower() == motion.ToLower())))
          this.cmbMotion.Items.Add((object) motion);
      }
    }

    private void LoadSubSheets(IEnumerable<MotionSheet> sheets)
    {
      foreach (MotionSheet sheet in sheets)
      {
        this.cmbSheet.Items.Add((object) sheet);
        this.LoadMotions((IEnumerable<MSMotion>) sheet.Motions);
        this.LoadSubSheets((IEnumerable<MotionSheet>) sheet.SubSheets);
      }
    }

    private void LoadMotions(IEnumerable<MSMotion> motions)
    {
      foreach (MSMotion motion1 in motions)
      {
        MSMotion motion = motion1;
        if (!this._motions.Any<string>((Func<string, bool>) (x => x.ToLower() == motion.Name.ToLower())))
          this._motions.Add(motion.Name);
      }
    }

    public void Select(
      MotionSheet sheet,
      MSMotion motion,
      string[] filename,
      int chance,
      MSAnimation change)
    {
      this.Changing = change;
      this.cmbSheet.SelectedItem = (object) sheet;
      this.cmbMotion.SelectedItem = motion == null ? (object) (string) null : (object) motion.Name;
      this.txtFilename.Text = filename == null ? (string) null : string.Join(", ", filename);
      this.nmChance.Value = (Decimal) chance;
      this.UpdateFilename();
    }

    private void txtSheet_TextChanged(object sender, EventArgs e)
    {
      if (string.IsNullOrEmpty(this.txtSheet.Text))
        return;
      if (this.cmbSheet.Items.OfType<MotionSheet>().Any<MotionSheet>((Func<MotionSheet, bool>) (x => x.ToString().ToLower() == this.txtSheet.Text.ToLower())))
        this.cmbSheet.SelectedItem = (object) this.cmbSheet.Items.OfType<MotionSheet>().First<MotionSheet>((Func<MotionSheet, bool>) (x => x.ToString().ToLower() == this.txtSheet.Text.ToLower()));
      else
        this.cmbSheet.SelectedIndex = -1;
    }

    private void txtMotion_TextChanged(object sender, EventArgs e)
    {
      if (!string.IsNullOrEmpty(this.txtMotion.Text))
      {
        if (this.cmbMotion.Items.OfType<string>().Any<string>((Func<string, bool>) (x => x.ToLower() == this.txtMotion.Text.ToLower())))
          this.cmbMotion.SelectedItem = (object) this.cmbMotion.Items.OfType<string>().First<string>((Func<string, bool>) (x => x.ToLower() == this.txtMotion.Text.ToLower()));
        else
          this.cmbMotion.SelectedIndex = -1;
      }
      this.UpdateFilename();
    }

    private void cmbSheet_SelectedIndexChanged(object sender, EventArgs e)
    {
      if (this.cmbSheet.SelectedIndex < 0 || this.txtSheet.Text == null || !(this.txtSheet.Text.ToLower() != this.cmbSheet.SelectedItem.ToString().ToLower()))
        return;
      this.txtSheet.Text = (string) null;
    }

    private void cmbMotion_SelectedIndexChanged(object sender, EventArgs e)
    {
      if (this.cmbMotion.SelectedIndex >= 0 && this.txtMotion.Text != null && this.txtMotion.Text.ToLower() != this.cmbMotion.SelectedItem.ToString().ToLower())
        this.txtMotion.Text = (string) null;
      this.UpdateFilename();
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
      if (this.Save == null || !this.Save(this))
        return;
      this.Close();
    }

    private void btnCancel_Click(object sender, EventArgs e) => this.Close();

    private void UpdateFilename()
    {
      if (this.Changing != null)
        return;
      string str = (this.SelectedMotion ?? "").ToLower();
      if (str.Length > 1)
        str = str.Substring(0, 1).ToUpper() + str.Substring(1);
      this.txtFilename.Text = this.ModelName + "_" + str + ".APack";
    }

    private void txtFilename_TextChanged(object sender, EventArgs e)
    {
      if (string.IsNullOrEmpty(this.txtFilename.Text))
        return;
      bool flag = false;
      string text = this.txtFilename.Text;
      string[] separator = new string[1]{ "," };
      foreach (string str in text.Split(separator, StringSplitOptions.None))
      {
        string path2 = this.txtFilename.Text.Trim();
        flag = ((flag ? 1 : 0) | (string.IsNullOrEmpty(path2) ? 1 : (File.Exists(Path.Combine(this.AnimationsFolder, path2)) ? 1 : 0))) != 0;
      }
      if (flag && this.txtFilename.BackColor != Color.LightYellow)
      {
        this.txtFilename.BackColor = Color.LightYellow;
      }
      else
      {
        if (flag || !(this.txtFilename.BackColor != SystemColors.Window))
          return;
        this.txtFilename.BackColor = SystemColors.Window;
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
      this.label5 = new Label();
      this.txtSheet = new TextBox();
      this.label6 = new Label();
      this.cmbSheet = new ComboBox();
      this.label4 = new Label();
      this.txtMotion = new TextBox();
      this.label3 = new Label();
      this.cmbMotion = new ComboBox();
      this.btnCancel = new Button();
      this.btnSave = new Button();
      this.label2 = new Label();
      this.nmChance = new NumericUpDown();
      this.label1 = new Label();
      this.txtFilename = new TextBox();
      this.panel1.SuspendLayout();
      this.nmChance.BeginInit();
      this.SuspendLayout();
      this.panel1.BorderStyle = BorderStyle.FixedSingle;
      this.panel1.Controls.Add((Control) this.label5);
      this.panel1.Controls.Add((Control) this.txtSheet);
      this.panel1.Controls.Add((Control) this.label6);
      this.panel1.Controls.Add((Control) this.cmbSheet);
      this.panel1.Controls.Add((Control) this.label4);
      this.panel1.Controls.Add((Control) this.txtMotion);
      this.panel1.Controls.Add((Control) this.label3);
      this.panel1.Controls.Add((Control) this.cmbMotion);
      this.panel1.Controls.Add((Control) this.btnCancel);
      this.panel1.Controls.Add((Control) this.btnSave);
      this.panel1.Controls.Add((Control) this.label2);
      this.panel1.Controls.Add((Control) this.nmChance);
      this.panel1.Controls.Add((Control) this.label1);
      this.panel1.Controls.Add((Control) this.txtFilename);
      this.panel1.Dock = DockStyle.Fill;
      this.panel1.Location = new Point(0, 0);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(349, 238);
      this.panel1.TabIndex = 0;
      this.label5.AutoSize = true;
      this.label5.Location = new Point(90, 52);
      this.label5.Name = "label5";
      this.label5.Size = new Size(41, 13);
      this.label5.TabIndex = 2;
      this.label5.Text = "custom";
      this.txtSheet.Location = new Point(137, 49);
      this.txtSheet.Name = "txtSheet";
      this.txtSheet.Size = new Size(156, 20);
      this.txtSheet.TabIndex = 3;
      this.txtSheet.TextChanged += new EventHandler(this.txtSheet_TextChanged);
      this.label6.AutoSize = true;
      this.label6.Location = new Point(38, 25);
      this.label6.Name = "label6";
      this.label6.Size = new Size(35, 13);
      this.label6.TabIndex = 0;
      this.label6.Text = "Sheet";
      this.cmbSheet.DropDownStyle = ComboBoxStyle.DropDownList;
      this.cmbSheet.FormattingEnabled = true;
      this.cmbSheet.Location = new Point(93, 22);
      this.cmbSheet.Name = "cmbSheet";
      this.cmbSheet.Size = new Size(200, 21);
      this.cmbSheet.TabIndex = 1;
      this.cmbSheet.SelectedIndexChanged += new EventHandler(this.cmbSheet_SelectedIndexChanged);
      this.label4.AutoSize = true;
      this.label4.Location = new Point(90, 105);
      this.label4.Name = "label4";
      this.label4.Size = new Size(41, 13);
      this.label4.TabIndex = 6;
      this.label4.Text = "custom";
      this.txtMotion.Location = new Point(137, 102);
      this.txtMotion.Name = "txtMotion";
      this.txtMotion.Size = new Size(156, 20);
      this.txtMotion.TabIndex = 7;
      this.txtMotion.TextChanged += new EventHandler(this.txtMotion_TextChanged);
      this.label3.AutoSize = true;
      this.label3.Location = new Point(38, 78);
      this.label3.Name = "label3";
      this.label3.Size = new Size(39, 13);
      this.label3.TabIndex = 4;
      this.label3.Text = "Motion";
      this.cmbMotion.DropDownStyle = ComboBoxStyle.DropDownList;
      this.cmbMotion.FormattingEnabled = true;
      this.cmbMotion.Location = new Point(93, 75);
      this.cmbMotion.Name = "cmbMotion";
      this.cmbMotion.Size = new Size(200, 21);
      this.cmbMotion.TabIndex = 5;
      this.cmbMotion.SelectedIndexChanged += new EventHandler(this.cmbMotion_SelectedIndexChanged);
      this.btnCancel.DialogResult = DialogResult.Cancel;
      this.btnCancel.Location = new Point(218, 189);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 20);
      this.btnCancel.TabIndex = 13;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
      this.btnSave.Location = new Point(137, 189);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 20);
      this.btnSave.TabIndex = 12;
      this.btnSave.Text = "Save";
      this.btnSave.UseVisualStyleBackColor = true;
      this.btnSave.Click += new EventHandler(this.btnSave_Click);
      this.label2.AutoSize = true;
      this.label2.Location = new Point(38, 156);
      this.label2.Name = "label2";
      this.label2.Size = new Size(44, 13);
      this.label2.TabIndex = 10;
      this.label2.Text = "Chance";
      this.nmChance.Location = new Point(93, 154);
      this.nmChance.Maximum = new Decimal(new int[4]
      {
        1000,
        0,
        0,
        0
      });
      this.nmChance.Minimum = new Decimal(new int[4]
      {
        1,
        0,
        0,
        int.MinValue
      });
      this.nmChance.Name = "nmChance";
      this.nmChance.Size = new Size(73, 20);
      this.nmChance.TabIndex = 11;
      this.nmChance.Value = new Decimal(new int[4]
      {
        1,
        0,
        0,
        int.MinValue
      });
      this.label1.AutoSize = true;
      this.label1.Location = new Point(38, 131);
      this.label1.Name = "label1";
      this.label1.Size = new Size(49, 13);
      this.label1.TabIndex = 8;
      this.label1.Text = "Filename";
      this.txtFilename.Location = new Point(93, 128);
      this.txtFilename.Name = "txtFilename";
      this.txtFilename.Size = new Size(200, 20);
      this.txtFilename.TabIndex = 9;
      this.txtFilename.TextChanged += new EventHandler(this.txtFilename_TextChanged);
      this.AcceptButton = (IButtonControl) this.btnSave;
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.CancelButton = (IButtonControl) this.btnCancel;
      this.ClientSize = new Size(349, 238);
      this.Controls.Add((Control) this.panel1);
      this.FormBorderStyle = FormBorderStyle.None;
      this.Name = nameof (NewAnimation);
      this.Text = "EditAnimations";
      this.panel1.ResumeLayout(false);
      this.panel1.PerformLayout();
      this.nmChance.EndInit();
      this.ResumeLayout(false);
    }
  }
}
