using System;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace WinFormsApp1
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string enteredOtp = textBox1.Text;

            if (enteredOtp == UserData.LastOtp)
            {
                MessageBox.Show("OTP Verified! Login complete.");

                Form4 dashboard = new Form4(); // or whatever your main form is
                dashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid OTP.");
            }
        }
    }
}
