using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03_02
{
    public partial class SoanThaoVB : Form
    {
        public SoanThaoVB()
        {
            InitializeComponent();
        }

        private void hệThốngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            
        }

        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;

            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                richText.ForeColor = fontDlg.Color;
                richText.Font = fontDlg.Font;
            }
        }

        private void richText_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void SoanThaoVB_Load(object sender, EventArgs e)
        {
            toolStripComboBox1.Text = "Tahoma";
            toolStripComboBox2.Text = "14";

            foreach (FontFamily font in new InstalledFontCollection().Families)
            {
                toolStripComboBox1.Items.Add(font.Name);
            }

            List<int> listSize = new List<int>
    { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };

            foreach (var s in listSize)
            {
                toolStripComboBox2.Items.Add(s);
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            richText.Clear();
            toolStripComboBox1.Text = "Tahoma";
            toolStripComboBox2.Text = "14";
            richText.Font = new Font("Tahoma", 14);
        }

        private void mởTậpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog(); ofd.Filter = "Text file (*.txt)|*.txt|Rich text file (*.rtf)|*.rtf"; if (ofd.ShowDialog() == DialogResult.OK) { if (ofd.FileName.EndsWith(".rtf")) richText.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText); else richText.LoadFile(ofd.FileName, RichTextBoxStreamType.PlainText); }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Rich text file (*.rtf)|*.rtf";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                richText.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                MessageBox.Show("Đã lưu thành công!");
            }
        }

        private void lưuNộiDungVănBảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Rich text file (*.rtf)|*.rtf";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                richText.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                MessageBox.Show("Đã lưu thành công!");
            }
        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {
        }

        private void toolStripComboBox2_Click(object sender, EventArgs e)
        {
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            Font current = richText.SelectionFont;

            if (current != null)
            {
                FontStyle style = current.Style ^ FontStyle.Bold;
                richText.SelectionFont = new Font(current.FontFamily, current.Size, style);
            }
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            Font current = richText.SelectionFont;

            if (current != null)
            {
                FontStyle style = current.Style ^ FontStyle.Italic;
                richText.SelectionFont = new Font(current.FontFamily, current.Size, style);
            }
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            Font current = richText.SelectionFont;

            if (current != null)
            {
                FontStyle style = current.Style ^ FontStyle.Underline;
                richText.SelectionFont = new Font(current.FontFamily, current.Size, style);
            }
        }

        private void tạoMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richText.Clear();
            toolStripComboBox1.Text = "Tahoma";
            toolStripComboBox2.Text = "14";
            richText.Font = new Font("Tahoma", 14);
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void toolStripComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (richText.SelectionFont == null) return;

            string fontName = toolStripComboBox1.SelectedItem.ToString();
            float size = richText.SelectionFont.Size;
            FontStyle style = richText.SelectionFont.Style;

            richText.SelectionFont = new Font(fontName, size, style);
        }

        private void toolStripComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (richText.SelectionFont == null) return;

            float newSize = float.Parse(toolStripComboBox2.SelectedItem.ToString());
            string fontName = richText.SelectionFont.FontFamily.Name;
            FontStyle style = richText.SelectionFont.Style;

            richText.SelectionFont = new Font(fontName, newSize, style);
        }

        private void toolStripButton5_Click_1(object sender, EventArgs e)
        {

        }

        private void tạoMớiToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }
    }

}
