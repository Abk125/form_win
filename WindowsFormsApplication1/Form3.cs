using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form3 : Form
    {
        string[] a;

        public Form3()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("لطفا اطلاعات را تکمیل کنید");

            }
            else
            {

                string[] a = new string[1];

                string n = textBox1.Text;

                for (int i = 0; i < 1; i++)  
                {
                    a[i] = n;
                }

                string message = "  اطلاعات شما ثبت شد باتشکر";

                for (int i = 0; i < 1; i++)
                {
message += a[i];
                }

                MessageBox.Show(message);

                textBox1.ResetText();
                textBox2.ResetText();
                textBox3.ResetText();
                textBox4.ResetText();
            }
        }
        

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 asd = new Form1();
            asd.Show();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }
    }
}
