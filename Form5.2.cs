using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PracticeWork5._1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "";
            DialogResult dialogresult = folderBrowserDialog1.ShowDialog();
            if (dialogresult == DialogResult.OK)
            { 
                label1.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string fn;
            textBox1.Text = "";
            DialogResult dialogresult = folderBrowserDialog1.ShowDialog();
            if (dialogresult == DialogResult.OK)
            {
                openFileDialog1.InitialDirectory = folderBrowserDialog1.SelectedPath;
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    fn = openFileDialog1.FileName;
                    this.Text = fn;
                    try
                    {
                        System.IO.StreamReader sr =
                        new System.IO.StreamReader(fn);
                        textBox1.Text = sr.ReadToEnd();
                        textBox1.SelectionStart = textBox1.TextLength;
                        sr.Close();
                    }
                    catch (Exception exc)
                    {
                        MessageBox.Show("Помилка читання файла.\n" + exc.ToString(), "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
