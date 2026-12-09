using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Temdegleliin_Devter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupFileMenu();
            SetupEditMenu();
            SetupToolbarEvents();
            SetupTabsAndRichTextBoxes();
            UpdateCursorPosition();
        }

        private void SetupFileMenu()
        {
            файлToolStripMenuItem.DropDownItems.Clear();
            файлToolStripMenuItem.DropDownItems.Add("Шинэ таб", null, (s, e) => AddNewTab("Тэмдэглэл*", "", true));
            файлToolStripMenuItem.DropDownItems.Add("Нээх...", null, (s, e) => OpenFile());
            файлToolStripMenuItem.DropDownItems.Add("Хадгалах...", null, (s, e) => SaveFile());
            файлToolStripMenuItem.DropDownItems.Add(new ToolStripSeparator());
            файлToolStripMenuItem.DropDownItems.Add("Гарах", null, (s, e) => Close());
        }

        private void SetupEditMenu()
        {
            засварToolStripMenuItem.DropDownItems.Clear();
            засварToolStripMenuItem.DropDownItems.Add("Cut", null, (s, e) => GetActiveRichTextBox()?.Cut());
            засварToolStripMenuItem.DropDownItems.Add("Copy", null, (s, e) => GetActiveRichTextBox()?.Copy());
            засварToolStripMenuItem.DropDownItems.Add("Paste", null, (s, e) => GetActiveRichTextBox()?.Paste());
            засварToolStripMenuItem.DropDownItems.Add(new ToolStripSeparator());
            засварToolStripMenuItem.DropDownItems.Add("Undo", null, (s, e) => GetActiveRichTextBox()?.Undo());
            засварToolStripMenuItem.DropDownItems.Add("Redo", null, (s, e) => GetActiveRichTextBox()?.Redo());
        }

        private void SetupToolbarEvents()
        {
            newToolStripButton.Click += (s, e) => AddNewTab("Тэмдэглэл*", "", true);
            openToolStripButton.Click += (s, e) => OpenFile();
            saveToolStripButton.Click += (s, e) => SaveFile();
            cutToolStripButton.Click += (s, e) => GetActiveRichTextBox()?.Cut();
            copyToolStripButton.Click += (s, e) => GetActiveRichTextBox()?.Copy();
            pasteToolStripButton.Click += (s, e) => GetActiveRichTextBox()?.Paste();
            helpToolStripButton.Click += aboutToolStripMenuItem_Click;
        }

        private void SetupTabsAndRichTextBoxes()
        {
            tabControl1.SelectedIndexChanged += (s, e) => UpdateCursorPosition();

            foreach (TabPage page in tabControl1.TabPages)
            {
                RichTextBox? rtb = null;
                foreach (Control c in page.Controls)
                {
                    if (c is RichTextBox existing)
                    {
                        rtb = existing;
                        break;
                    }
                }

                if (rtb == null)
                {
                    rtb = new RichTextBox
                    {
                        Dock = DockStyle.Fill,
                        Font = new Font("Consolas", 12F),
                        Text = "Энд текстээ бичнэ",
                        BorderStyle = BorderStyle.None
                    };
                    page.Controls.Add(rtb);
                }
                else if (string.IsNullOrEmpty(rtb.Text))
                {
                    rtb.Text = "Энд текстээ бичнэ";
                }

                AttachRichTextBoxEvents(page, rtb);
            }
        }

        private void AttachRichTextBoxEvents(TabPage page, RichTextBox rtb)
        {
            rtb.SelectionChanged += (s, e) => UpdateCursorPosition();
            rtb.TextChanged += (s, e) =>
            {
                if (!page.Text.EndsWith("*"))
                    page.Text += "*";
                UpdateCursorPosition();
            };
        }

        private void aboutToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var aboutForm = new AboutForm();
            aboutForm.ShowDialog(this);
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            UpdateCursorPosition();
        }

        private void statusStrip1_ItemClicked(object? sender, ToolStripItemClickedEventArgs e)
        {
            UpdateCursorPosition();
        }

        private void AddNewTab(string title, string content, bool isDirty)
        {
            var page = new TabPage(title);
            var rtb = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 12F),
                Text = content,
                BorderStyle = BorderStyle.None
            };

            AttachRichTextBoxEvents(page, rtb);
            page.Controls.Add(rtb);
            tabControl1.TabPages.Add(page);
            tabControl1.SelectedTab = page;
            rtb.Focus();
            UpdateCursorPosition();
        }

        private RichTextBox? GetActiveRichTextBox()
        {
            if (tabControl1.SelectedTab == null) return null;

            foreach (Control c in tabControl1.SelectedTab.Controls)
            {
                if (c is RichTextBox rtb)
                    return rtb;
            }
            return null;
        }

        private void UpdateCursorPosition()
        {
            var rtb = GetActiveRichTextBox();
            if (rtb == null || tabControl1.SelectedTab == null) return;

            int index = rtb.SelectionStart;
            int line = rtb.GetLineFromCharIndex(index) + 1;
            int firstCharInLine = rtb.GetFirstCharIndexFromLine(line - 1);
            int col = index - firstCharInLine + 1;

            toolStripStatusLabel2.Text = $"Мөр: {line}";
            toolStripStatusLabel3.Text = $"Багана: {col}";
            toolStripStatusLabel4.Text = $"Line : {line}";
            this.Text = $"Тэмдэглэлийн дэвтэр [ {tabControl1.SelectedTab.Text.TrimEnd('*')} ]";
        }

        private void OpenFile()
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string text = File.ReadAllText(ofd.FileName);
                AddNewTab(Path.GetFileName(ofd.FileName), text, false);
                toolStripStatusLabel1.Text = $"Нээсэн: {ofd.FileName}";
            }
        }

        private void SaveFile()
        {
            var rtb = GetActiveRichTextBox();
            if (rtb == null) return;

            using var sfd = new SaveFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, rtb.Text);
                if (tabControl1.SelectedTab != null)
                    tabControl1.SelectedTab.Text = Path.GetFileName(sfd.FileName);
                toolStripStatusLabel1.Text = $"Хадгалсан: {sfd.FileName}";
            }
        }
    }
}