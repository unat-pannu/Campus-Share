using System;
using System.Net.Mail;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text;
            string password = textBox2.Text;

            if (email == UserData.Email && password == UserData.Password)
            {
                // Generate OTP
                Random r = new Random();
                UserData.LastOtp = r.Next(100000, 999999).ToString();

                try
                {
                    MailMessage msg = new MailMessage();
                    msg.To.Add(email);
                    msg.From = new MailAddress("yourgmail@gmail.com");
                    msg.Subject = "Your Login OTP";
                    msg.Body = $"Your OTP is: {UserData.LastOtp}";

                    SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587)
                    {
                        EnableSsl = true,
                        Credentials = new System.Net.NetworkCredential("yourgmail@gmail.com", "yourAppPassword")
                    };

                    smtp.Send(msg);
                }
                catch
                {
                    MessageBox.Show("Error sending OTP email.");
                    return;
                }

                MessageBox.Show("Login correct. OTP sent!");

                Form3 otpForm = new Form3();
                otpForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid email or password.");
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 signup = new Form1();
            signup.Show();
            this.Hide();
        }
    }
}
