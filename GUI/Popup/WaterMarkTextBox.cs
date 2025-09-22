// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.GUI.Popup.WaterMarkTextBox
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using System;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace RYL_Model_Converter.GUI.Popup
{
  public class WaterMarkTextBox : TextBox
  {
    private Font oldFont = (Font) null;
    private bool waterMarkTextEnabled = false;
    private Color _waterMarkColor = Color.Gray;
    private string _waterMarkText = "Water Mark";

    public Color WaterMarkColor
    {
      get => this._waterMarkColor;
      set
      {
        this._waterMarkColor = value;
        this.Invalidate();
      }
    }

    public string WaterMarkText
    {
      get => this._waterMarkText;
      set
      {
        this._waterMarkText = value;
        this.Invalidate();
      }
    }

    public WaterMarkTextBox() => this.JoinEvents(true);

    protected override void OnCreateControl()
    {
      base.OnCreateControl();
      this.WaterMark_Toggel((object) null, (EventArgs) null);
    }

    protected override void OnPaint(PaintEventArgs args)
    {
      Font font = new Font(this.Font.FontFamily, this.Font.Size, this.Font.Style, this.Font.Unit);
      SolidBrush solidBrush = new SolidBrush(this.WaterMarkColor);
      args.Graphics.DrawString(this.waterMarkTextEnabled ? this.WaterMarkText : this.Text, font, (Brush) solidBrush, new PointF(0.0f, 0.0f));
      base.OnPaint(args);
    }

    private void JoinEvents(bool join)
    {
      if (!join)
        return;
      this.TextChanged += new EventHandler(this.WaterMark_Toggel);
      this.LostFocus += new EventHandler(this.WaterMark_Toggel);
      this.FontChanged += new EventHandler(this.WaterMark_FontChanged);
    }

    private void WaterMark_Toggel(object sender, EventArgs args)
    {
      if (this.Text.Length <= 0)
        this.EnableWaterMark();
      else
        this.DisbaleWaterMark();
    }

    private void EnableWaterMark()
    {
      this.oldFont = new Font(this.Font.FontFamily, this.Font.Size, this.Font.Style, this.Font.Unit);
      this.SetStyle(ControlStyles.UserPaint, true);
      this.waterMarkTextEnabled = true;
      this.Refresh();
    }

    private void DisbaleWaterMark()
    {
      this.waterMarkTextEnabled = false;
      this.SetStyle(ControlStyles.UserPaint, false);
      if (this.oldFont == null)
        return;
      this.Font = new Font(this.oldFont.FontFamily, this.oldFont.Size, this.oldFont.Style, this.oldFont.Unit);
    }

    private void WaterMark_FontChanged(object sender, EventArgs args)
    {
      if (!this.waterMarkTextEnabled)
        return;
      this.oldFont = new Font(this.Font.FontFamily, this.Font.Size, this.Font.Style, this.Font.Unit);
      this.Refresh();
    }
  }
}
