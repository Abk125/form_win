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
    public partial class Form1 : Form
    {
        public Form1()
        {

            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            while (true)
            {
            
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 form2 = new Form2();
            form2.Show();
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form3 asd = new Form3();
            asd.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (textBox1.Text=="")
            {
                MessageBox.Show("لطفا اطلاعات را تکمیل کنید");
            }
            else
            {
                MessageBox.Show("...درحال جستجو اندکی صبر کنید");
                button6.Visible = false;
                timer1.Enabled = true;
                
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int sec =+1;
            if (sec==1)
            {
                button6.Enabled = true;
                MessageBox.Show("جستجو به اتمام رسید");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form4 asd = new Form4();
            asd.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
