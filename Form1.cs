using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormatSe_ectionCombo
{
    public partial class Form1 : Form
    {
        ToolStripComboBox item;
        public Form1()
        {
            InitializeComponent();

            item = new ToolStripComboBox("CustomFormatCombo");
            this.htmlEditControl1.ToolStripItems.Add(item);

            item.SelectedIndexChanged += Item_SelectedIndexChanged;
            this.htmlEditControl1.CurrentSelectionInfoUpdated += HtmlEditControl1_CurrentSelectionInfoUpdated;

            item.Items.Add("Paragraph");
            item.Items.Add("Heading 1");
            item.Items.Add("Heading 2");
            item.Items.Add("Heading 3");

            this.htmlEditControl1.HiddenButtons = "tsbInsertSymbol";
        }

        private void HtmlEditControl1_CurrentSelectionInfoUpdated(object sender, Zoople.SelectionInfoUpdatedEventArgs e)
        {
            item.Text = e.SelectionStatus.FormatBlockType;
        }

        private void Item_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.htmlEditControl1.Document.ExecCommand("FormatBlock", false, item.Text);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
