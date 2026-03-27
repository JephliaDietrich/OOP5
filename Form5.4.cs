using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PracticeWork5._4
{
    public partial class Form1 : Form
    {
        List<Image> images = new List<Image>();
        int currentIndex = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            images.Add(Properties.Resources.img1);
            images.Add(Properties.Resources.img2);
            images.Add(Properties.Resources.img3);
            images.Add(Properties.Resources.img4);

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

            pictureBox1.Image = images[currentIndex];
        }

        private void button2_Click(object sender, EventArgs e)
        {
            currentIndex++;

            if (currentIndex >= images.Count)
                currentIndex = 0;

            pictureBox1.Image = images[currentIndex];
        }

        private void button3_Click(object sender, EventArgs e)
        {
            currentIndex--;

            if (currentIndex < 0)
                currentIndex = images.Count - 1;

            pictureBox1.Image = images[currentIndex];
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                pictureBox1.Refresh();
            }
        }
    }
}
