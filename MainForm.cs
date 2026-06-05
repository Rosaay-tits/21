using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Lab21_Variant1
{
    public class EditorChild : Form
    {
        public RichTextBox Editor { get; private set; }
        public EditorChild()
        {
            Text = "Документ";
            Editor = new RichTextBox();
            Editor.Dock = DockStyle.Fill;
            Editor.AcceptsTab = true;
            Controls.Add(Editor);
        }
    }

    public class MainForm : Form
    {
        private MenuStrip menu;
        private bool ukrainian = true;

        public MainForm()
        {
            Text = "Лабораторна робота 21. MDI редактор";
            Width = 900;
            Height = 650;
            IsMdiContainer = true;
            menu = new MenuStrip();
            Controls.Add(menu);
            MainMenuStrip = menu;
            BuildMenu();
            NewDocument();
        }

        private void BuildMenu()
        {
            menu.Items.Clear();
            ToolStripMenuItem file = new ToolStripMenuItem(ukrainian ? "Файл" : "File");
            file.DropDownItems.Add("Новий", null, delegate { NewDocument(); });
            file.DropDownItems.Add("Відкрити", null, delegate { OpenDocument(); });
            file.DropDownItems.Add("Зберегти RTF", null, delegate { SaveDocument(); });
            ToolStripMenuItem edit = new ToolStripMenuItem(ukrainian ? "Правка" : "Edit");
            edit.DropDownItems.Add("Вирізати", null, delegate { Current().Editor.Cut(); });
            edit.DropDownItems.Add("Копіювати", null, delegate { Current().Editor.Copy(); });
            edit.DropDownItems.Add("Вставити", null, delegate { Current().Editor.Paste(); });
            ToolStripMenuItem format = new ToolStripMenuItem(ukrainian ? "Формат" : "Format");
            format.DropDownItems.Add("Шрифт", null, delegate { ChangeFont(); });
            format.DropDownItems.Add("Ліворуч", null, delegate { Align(HorizontalAlignment.Left); });
            format.DropDownItems.Add("Центр", null, delegate { Align(HorizontalAlignment.Center); });
            format.DropDownItems.Add("Праворуч", null, delegate { Align(HorizontalAlignment.Right); });
            format.DropDownItems.Add("Зображення", null, delegate { InsertImage(); });
            format.DropDownItems.Add("Підсвітити C#", null, delegate { Highlight(); });
            ToolStripMenuItem lang = new ToolStripMenuItem(ukrainian ? "Мова" : "Language");
            lang.DropDownItems.Add("UA/EN", null, delegate { ukrainian = !ukrainian; BuildMenu(); });
            menu.Items.Add(file); menu.Items.Add(edit); menu.Items.Add(format); menu.Items.Add(lang);
        }

        private EditorChild Current()
        {
            if (ActiveMdiChild == null) NewDocument();
            return (EditorChild)ActiveMdiChild;
        }

        private void NewDocument()
        {
            EditorChild child = new EditorChild();
            child.MdiParent = this;
            child.Show();
        }

        private void OpenDocument()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "RTF|*.rtf|Text|*.txt|All|*.*";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                NewDocument();
                if (Path.GetExtension(dialog.FileName).ToLower() == ".rtf")
                    Current().Editor.LoadFile(dialog.FileName);
                else
                    Current().Editor.Text = File.ReadAllText(dialog.FileName);
            }
        }

        private void SaveDocument()
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "RTF|*.rtf";
            if (dialog.ShowDialog() == DialogResult.OK) Current().Editor.SaveFile(dialog.FileName);
        }

        private void ChangeFont()
        {
            FontDialog dialog = new FontDialog();
            if (dialog.ShowDialog() == DialogResult.OK) Current().Editor.SelectionFont = dialog.Font;
        }

        private void Align(HorizontalAlignment alignment)
        {
            Current().Editor.SelectionAlignment = alignment;
        }

        private void InsertImage()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Images|*.png;*.jpg;*.bmp";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                Image image = Image.FromFile(dialog.FileName);
                Clipboard.SetImage(image);
                Current().Editor.Paste();
                image.Dispose();
            }
        }

        private void Highlight()
        {
            RichTextBox box = Current().Editor;
            int pos = box.SelectionStart;
            string[] words = { "class", "public", "private", "int", "string", "return", "using", "namespace" };
            box.SelectAll();
            box.SelectionColor = Color.Black;
            foreach (string word in words)
            {
                int index = 0;
                while ((index = box.Text.IndexOf(word, index, StringComparison.Ordinal)) >= 0)
                {
                    box.Select(index, word.Length);
                    box.SelectionColor = Color.Blue;
                    index += word.Length;
                }
            }
            box.Select(pos, 0);
        }
    }
}