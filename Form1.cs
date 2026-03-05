using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Timers;

namespace Reakcije
{
    public partial class Form1 : Form
    {
        Random rand = new Random();
        
        
        public Form1()
        {
            InitializeComponent();
            label2.Text = "0";
            label1.Text = "0";
            timer1.Start(); 
            timer1.Tick += TimerEvent;

            pictureBox1.Visible = false;
            label1.Visible = true;
            label2.Visible = true;
            textBox1.Visible = false;
            button2.Visible = false;
            button3.Visible = false;
            button4.Visible = false;
            GameStart.Visible = true;

            CountdownTimer.Start();
            timeleft = 15;
            label3.Text = timeleft + " seconds left";
            if(timeleft <= 0)
            {
                GameOver();
            }
        }

        int timeleft = 0;
        int score = 0;
        int total = 0;
        private void StartGame()
        {
            pictureBox1.Visible = false;
            label1.Visible = true;
            label2.Visible = true;
            textBox1.Visible = false;
            button2.Visible = false;
            button3.Visible = false;
            button4.Visible = false;
            GameStart.Visible = true;
        }

        public void GameOver()
        {
                timer1.Stop();
                CountdownTimer.Stop();
                pictureBox1.Visible = false;
                label1.Visible = false;
                label2.Visible = false;
                label3.Visible = false;
                button3.Visible = true;
                button4.Visible = true;
                textBox1.Visible = true;
                button2.Visible = true;
            
        }
        private void TimerEvent(object sender, EventArgs e)
        {   
            int maxWidth = Math.Min(this.Width - pictureBox1.Width, this.Width);
            int maxHeight = Math.Min(this.Height - pictureBox1.Height, this.Height);
            pictureBox1.Location = new System.Drawing.Point(rand.Next(0, this.Width), rand.Next(0, this.Height));
            label1.Text = "Score: " + score;
            label2.Text = "Total: " + total++;
            CountdownTimer.Start();
            label3.Text = timeleft + " seconds left";

            if (timeleft > 0)
            {
                timeleft--;
                label3.Text = timeleft + "seconds left ";
            }
            else
            {

                GameOver();
            }



        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
            label1.Text = "Score: " + score++;
            label2.Text = "Total: " + total++;
            timer1.Stop();
            Task.Delay(1000).ContinueWith(t => timer1.Start());
            timer1.Start();
            int maxWidth = Math.Min(this.Width - pictureBox1.Width, this.Width);
            int maxHeight = Math.Min(this.Height - pictureBox1.Height, this.Height);
            pictureBox1.Location = new System.Drawing.Point(rand.Next(0, this.Width), rand.Next(0, this.Height));
            CountdownTimer.Start();
            label3.Text = timeleft + " seconds left";
            if (timeleft > 0)
            {
                timeleft--;
                label3.Text = timeleft + "seconds left ";
            }
            else
            {

                GameOver();
            }
        }

        private void GameStart_Click(object sender, EventArgs e)
        {
            CountdownTimer.Start();

            label3.Text = timeleft + " seconds left";
            pictureBox1.Visible = true;
            label1.Visible = true;
            label2.Visible = true;
            GameStart.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            timer1.Tick += TimerEvent;
            timer1.Start();
            CountdownTimer.Start();
            label3.Show();
            StartGame();
            score = 0;
            total = 0;
            timeleft = 15;


        }

        private void label3_Click(object sender, EventArgs e)
        {
            CountdownTimer.Start();
            timer1.Tick += TimerEvent;
            timeleft--;
            label3.Text = timeleft + " seconds left";
        }

        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            if (timeleft > 0)
            {
                 timeleft --;
                label3.Text = timeleft + "seconds left ";
            }
            else
            {

                GameOver();
            }
        }
    }
}
