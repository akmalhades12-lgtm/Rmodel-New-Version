// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Popup.CryptoPanel
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

#nullable disable
namespace RYL_Model_Converter.GUI.Popup
{
  [DefaultEvent("Changed")]
  public class CryptoPanel : UserControl
  {
    private static Color OkColor = SystemColors.Window;
    private static Color ErrorColor = Color.OrangeRed;
    private IContainer components = (IContainer) null;
    private ComboBox cmbType;
    private Label label1;
    private Label label2;
    public TextBox txtValue;

    public event Action<CryptoPanel> Changed;

    public CryptoPanel()
    {
      this.InitializeComponent();
      this.cmbType.SelectedIndex = 0;
    }

    private void txtValue_TextChanged(object sender, EventArgs e) => this.ValidateInner();

    private void cmbType_SelectedIndexChanged(object sender, EventArgs e) => this.ValidateInner();

    private bool ValidateCnt()
    {
      try
      {
        byte[] crypto = this.Crypto;
        return true;
      }
      catch (Exception ex)
      {
        return false;
      }
    }

    private void ValidateInner()
    {
      this.IsValidValue = this.ValidateCnt();
      this.txtValue.BackColor = this.IsValidValue ? CryptoPanel.OkColor : CryptoPanel.ErrorColor;
      Action<CryptoPanel> changed = this.Changed;
      if (changed == null)
        return;
      changed(this);
    }

    public bool IsValidValue { get; set; }

    public byte[] Crypto
    {
      get
      {
        if (string.IsNullOrWhiteSpace(this.txtValue.Text))
          return new byte[0];
        if (this.CryptoType == 0)
        {
          byte[] bytes = Encoding.ASCII.GetBytes(this.txtValue.Text.Trim());
          string str = Encoding.ASCII.GetString(bytes);
          if (this.txtValue.Text.Trim() != str)
            throw new Exception("Unknown characters used");
          return bytes;
        }
        string str1 = this.txtValue.Text.Trim();
        if (str1.Length > 2 && str1.Substring(0, 2).ToLower() == "0x")
          str1 = str1.Substring(2);
        byte[] crypto;
        if (str1.Length > 2 && str1[2] == ' ')
        {
          crypto = ((IEnumerable<string>) str1.Split(' ')).Select<string, byte>((Func<string, byte>) (x => Convert.ToByte(x, 16))).ToArray<byte>();
        }
        else
        {
          if (str1.Length % 2 != 0)
            str1 = "0" + str1;
          crypto = new byte[str1.Length / 2];
          for (int index = 0; index < str1.Length / 2; ++index)
            crypto[index] = Convert.ToByte(str1.Substring(index * 2, 2), 16);
        }
        return crypto;
      }
      set
      {
        if (this.CryptoType == 0)
        {
          this.txtValue.Text = Encoding.ASCII.GetString(value);
        }
        else
        {
          StringBuilder stringBuilder = new StringBuilder();
          for (int index = 0; index < value.Length; ++index)
          {
            stringBuilder.Append(string.Format("{0:X2}", (object) value[index]));
            if (index != value.Length - 1)
              stringBuilder.Append(' ');
          }
          this.txtValue.Text = stringBuilder.ToString();
        }
      }
    }

    public string CryptoSerialized
    {
      get => this.CryptoType.ToString() + "," + Convert.ToBase64String(this.Crypto);
      set
      {
        if (string.IsNullOrEmpty(value) || value.Length < 2)
        {
          this.CryptoType = 0;
          this.Crypto = (byte[]) null;
        }
        else
        {
          this.CryptoType = int.Parse(value.Substring(0, 1));
          this.Crypto = Convert.FromBase64String(value.Substring(2));
        }
      }
    }

    public int CryptoType
    {
      get => this.cmbType.SelectedIndex < 0 ? 0 : this.cmbType.SelectedIndex;
      set => this.cmbType.SelectedIndex = value;
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.cmbType = new ComboBox();
      this.txtValue = new TextBox();
      this.label1 = new Label();
      this.label2 = new Label();
      this.SuspendLayout();
      this.cmbType.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
      this.cmbType.FormattingEnabled = true;
      this.cmbType.Items.AddRange(new object[2]
      {
        (object) "Text",
        (object) "Hex"
      });
      this.cmbType.Location = new Point(307, 21);
      this.cmbType.Name = "cmbType";
      this.cmbType.Size = new Size(77, 21);
      this.cmbType.TabIndex = 0;
      this.cmbType.SelectedIndexChanged += new EventHandler(this.cmbType_SelectedIndexChanged);
      this.txtValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      this.txtValue.Location = new Point(3, 21);
      this.txtValue.Name = "txtValue";
      this.txtValue.Size = new Size(298, 20);
      this.txtValue.TabIndex = 1;
      this.txtValue.TextChanged += new EventHandler(this.txtValue_TextChanged);
      this.label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.label1.AutoSize = true;
      this.label1.Location = new Point(304, 0);
      this.label1.Name = "label1";
      this.label1.Size = new Size(34, 13);
      this.label1.TabIndex = 2;
      this.label1.Text = "Type:";
      this.label2.AutoSize = true;
      this.label2.Location = new Point(3, 0);
      this.label2.Name = "label2";
      this.label2.Size = new Size(37, 13);
      this.label2.TabIndex = 3;
      this.label2.Text = "Value:";
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.Controls.Add((Control) this.label2);
      this.Controls.Add((Control) this.label1);
      this.Controls.Add((Control) this.txtValue);
      this.Controls.Add((Control) this.cmbType);
      this.Name = nameof (CryptoPanel);
      this.Size = new Size(384, 44);
      this.ResumeLayout(false);
      this.PerformLayout();
    }
  }
}
