using System;
using System.Windows.Forms;

namespace lab11_seccounter
{
    public partial class Form1: Form
    {
        private int hours = 0;
        private int minutes = 0;
        private int seconds = 0;
        private int milliseconds = 0;
        public Form1()
        {
            InitializeComponent();
            timer1.Interval = 10;
        }

        private void Form1_Load(object sender, EventArgs e) {

        }

        private void start_BTN_Click(object sender, EventArgs e) {
            timer1.Start();

        }

        private void stop_BTN_Click(object sender, EventArgs e) {
            timer1.Stop();

        }

        private void reset_BTN_Click(object sender, EventArgs e) {
            timer1.Stop();
            hours = milliseconds = minutes = seconds = 0;
            label1.Text = "00:00:00:00";

        }

        private void timer1_Tick(object sender, EventArgs e) {
            milliseconds += 15;
            if (milliseconds >= 1000) {
                milliseconds = 0;
                seconds++;
            }
            if (seconds >= 60) {
                seconds = 0;
                minutes++;
            }
            if (minutes >= 60) {
                minutes = 0;
                hours++;
            }
            label1.Text = string.Format("{0:00}:{1:00}:{2:00}:{3:00}", hours, minutes, seconds, milliseconds);
        }
    }
}
