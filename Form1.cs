using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SD1.V1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"; 
            if (open.ShowDialog() == DialogResult.OK)
            {
                string content = File.ReadAllText(open.FileName);
                textBox1.Text = content;
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog(); 
            save.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"; 
            if (save.ShowDialog() == DialogResult.OK)
            { 
                File.WriteAllText(save.FileName, textBox1.Text); 
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Studentų Žurnalas - SD1 v1.0\nCreated by Basil\nOrganization: VVK", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
