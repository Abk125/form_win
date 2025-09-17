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
    public partial class Form4 : Form
    {
        string[] a = new string[1];
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string m = "اطلاعات  ثبت شد کتاب :";
         string c=textBox1.Text;
         for (int i = 0; i < 1; i++)
         {
             a[i] = c;
         }
         for (int i = 0; i < 1; i++)
         {
             m += a[i];
         }
         MessageBox.Show(m);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 asd = new Form1();
            asd.Show();
           
        }
    }
}
