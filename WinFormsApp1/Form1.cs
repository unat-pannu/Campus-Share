using System;
using System.Net.Mail;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text;
            string password = textBox2.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }
            UserData.Email = email;
            UserData.Password = password;
            Random r = new Random();
            UserData.LastOtp = r.Next(100000, 999999).ToString();

            try
            {
                MailMessage msg = new MailMessage();
                msg.To.Add(email);
                msg.From = new MailAddress("yourgmail@gmail.com");
                msg.Subject = "Your OTP Code";
                msg.Body = $"Your OTP is: {UserData.LastOtp}";

                SmtpClient smtp = new SmtpClient();
                smtp.Host = "smtp.gmail.com";
                smtp.Port = 587;
                smtp.EnableSsl = true;
                smtp.Credentials = new System.Net.NetworkCredential("yourgmail@gmail.com", "yourAppPassword");

                smtp.Send(msg);
            }
            catch
            {
                MessageBox.Show("Failed to send email. Check SMTP login.");
                return;
            }

            MessageBox.Show("Account created! OTP sent to your email.");
            Form3 otpForm = new Form3();
            otpForm.Show();
            this.Hide();
        }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form2 login = new Form2();
            login.Show();
            this.Hide();
        }
    }
}
