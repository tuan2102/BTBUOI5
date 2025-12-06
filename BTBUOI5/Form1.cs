using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTBUOI5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            foreach (FontFamily font in new System.Drawing.Text.InstalledFontCollection().Families)
            {
                cmbFonts.Items.Add(font.Name);
            }
            int[] sizes = new int[] { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int s in sizes) cmbSizes.Items.Add(s.ToString());
            cmbFonts.SelectedItem = "Tahoma";
            cmbSizes.SelectedItem = "14";
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            cmbFonts.SelectedItem = "Tahoma";
            cmbSizes.SelectedItem = "14";
            richTextBox1.Font = new Font("Tahoma", 14);
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    if (System.IO.Path.GetExtension(openFileDialog1.FileName).ToLower() == ".rtf")
                        richTextBox1.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.RichText);
                    else
                        richTextBox1.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.PlainText);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(openFileDialog1.FileName) || !System.IO.File.Exists(openFileDialog1.FileName))
            {
                saveFileDialog1.DefaultExt = "rtf";
                saveFileDialog1.Filter = "Rich Text Format|*.rtf|Text Files|*.txt|All files|*.*";
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        if (System.IO.Path.GetExtension(saveFileDialog1.FileName).ToLower() == ".rtf")
                            richTextBox1.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.RichText);
                        else
                            richTextBox1.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.PlainText);
                        MessageBox.Show("Lưu thành công.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
            else
            {
                try
                {
                    var path = openFileDialog1.FileName;
                    if (System.IO.Path.GetExtension(path).ToLower() == ".rtf")
                        richTextBox1.SaveFile(path, RichTextBoxStreamType.RichText);
                    else
                        richTextBox1.SaveFile(path, RichTextBoxStreamType.PlainText);
                    MessageBox.Show("Lưu thành công.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.ShowColor = true;
            fontDialog1.ShowApply = true;
            fontDialog1.ShowEffects = true;
            fontDialog1.ShowHelp = true;
            if (fontDialog1.ShowDialog() != DialogResult.Cancel)
            {
                richTextBox1.SelectionFont = fontDialog1.Font;
                richTextBox1.SelectionColor = fontDialog1.Color;
            }
        }

        private void cmbFonts_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplySelectionFont();
        }

        private void cmbSizes_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplySelectionFont();
        }

        private void ApplySelectionFont()
        {
            Font current = richTextBox1.SelectionFont ?? richTextBox1.Font ?? this.Font;
            string fontName = current.FontFamily.Name;
            if (cmbFonts.SelectedItem != null)
            {
                fontName = cmbFonts.SelectedItem.ToString();
            }
            float size = current.Size;
            if (cmbSizes.SelectedItem != null)
            {
                float parsed;
                if (float.TryParse(cmbSizes.SelectedItem.ToString(), out parsed)) size = parsed;
            }

            FontStyle style = current.Style;

            try
            {
                richTextBox1.SelectionFont = new Font(fontName, size, style);
            }
            catch { }
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Bold);
        }

        private void btnItalic_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Italic);
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Underline);
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionColor = cd.Color;
            }
        }

        private void ToggleStyle(FontStyle style)
        {
            if (richTextBox1.SelectionFont == null) return;
            Font old = richTextBox1.SelectionFont;
            FontStyle newStyle;
            if (old.Style.HasFlag(style)) newStyle = old.Style & ~style;
            else newStyle = old.Style | style;
            richTextBox1.SelectionFont = new Font(old.FontFamily, old.Size, newStyle);
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            string text = richTextBox1.Text;
            int words = 0;
            if (!string.IsNullOrWhiteSpace(text))
            {
                words = text.Split(new char[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
            }
            toolStripStatusLabel1.Text = "Words: " + words.ToString();
        }

        private void cmbFonts_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox1_SelectionChanged(object sender, EventArgs e)
        {
            var f = richTextBox1.SelectionFont;
            if (f != null)
            {
                btnBold.Checked = f.Bold;
                btnItalic.Checked = f.Italic;
                btnUnderline.Checked = f.Underline;
                try { cmbFonts.SelectedItem = f.FontFamily.Name; } catch { }
                try { cmbSizes.SelectedItem = ((int)f.Size).ToString(); } catch { }
            }
        }
    }
}
