using System;
using System.Windows.Forms;

namespace lab_11_ex_3
{
    public partial class Form1: Form
    {
        int i = 1;
        private void changeImage(int number) {
            switch (number) {
                case 1: pictureBox1.Image = Properties.Resources._1;break;
                case 2: pictureBox1.Image = Properties.Resources._2;break;
                case 3: pictureBox1.Image = Properties.Resources._3;break;
                case 4: pictureBox1.Image = Properties.Resources._4;break;
                
            }
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e) {
            i--;
            if (i < 1) i = 5;
            changeImage(i);
        }

        private void buttonnext_Click(object sender, EventArgs e) {
            i++;
            if (i > 5) i = 1;
            changeImage(i);
        }

        private void pictureBox1_Click(object sender, EventArgs e) {

        }
    }
}
