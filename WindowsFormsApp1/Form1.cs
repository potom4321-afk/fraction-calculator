using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            if (b.Text == "DROB" && label4.Text.Length != 0 && !(label4.Text.Contains("/")))
            {

                label4.Text += "/";
            }
            else if (label4.Text == "" &&  b.Text != "0" && b.Text != "DROB")
            {
                label4.Text += b.Text;
            }
            else if(b.Text != "DROB")
            {
                label4.Text += b.Text;
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            if (label4.Text.Length != 0 && label1.Text.Length == 0)
            {
                
                
                if (!(label4.Text.Contains("/"))) label4.Text += "/1";
                label3.Text = b.Text;
                label1.Text = label4.Text;
                label4.Text = "";
                

            }
        }
        string[] var1;
        string[] var2;
        private void button19_Click(object sender, EventArgs e)
        {
            
            if (label1.Text.Length != 0 && label1.Text.Length != 0)
            {
                if (!(label4.Text.Contains("/"))) label4.Text += "/1";
                var1 = label4.Text.Split('/');
                var2 = label1.Text.Split('/');
                DROB drob1 = new DROB(int.Parse(var1[0]), int.Parse(var1[1]));
                DROB drob2 = new DROB(int.Parse(var2[0]), int.Parse(var2[1]));
                switch (label3.Text)
                {
                    case "+":
                        label1.Text = "";
                        label3.Text = "";
                        label4.Text = $"{drob1 + drob2}";

                        break;
                    case "-":
                        label1.Text = "";
                        label3.Text = "";
                        label4.Text = $"{drob1 - drob2}";

                        break;
                    case "*":
                        label1.Text = "";
                        label3.Text = "";
                        label4.Text = $"{drob1 * drob2}";

                        break;
                    case "/":
                        label1.Text = "";
                        label3.Text = "";
                        label4.Text = $"{drob1 / drob2}";

                        break;
                }
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            label1.Text = "";
            label3.Text = "";
            label4.Text = "";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            label4.Text = "";
        }

        private void button17_Click(object sender, EventArgs e)
        {
            if (label4.Text.Length > 0) label4.Text = label4.Text.Remove(label4.Text.Length - 1);


        }
    }
}
