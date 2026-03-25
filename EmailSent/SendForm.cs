using MailKit.Net.Smtp;
using MimeKit;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmailSent
{
    public partial class SendForm : Form
    {
        public SendForm()
        {
            InitializeComponent();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = ofd.FileName;
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string subject = txtSubject.Text;
            string body = txtBody.Text;
            string file = txtPath.Text;

            btnSend.Enabled = false;
            await MySendEmail(subject, body, file);
            btnSend.Enabled = true;

            MessageBox.Show("Розсилку завершено!");
        }

        async Task MySendEmail(string subject, string body, string file)
        {
            string password = "eXje49AxopHt38Wg";
            string smtpServer = "smtp.ukr.net";
            int port = 2525;
            string from = "antonyuk.alisa7@ukr.net";

            var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress("Аліса", from));
            emailMessage.Subject = subject;

            string[] recipients = Vidprawka.AllEmails.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string address in recipients)
            {
                string cleanAddress = address.Trim();
                if (!string.IsNullOrEmpty(cleanAddress))
                {
                    emailMessage.To.Add(MailboxAddress.Parse(cleanAddress));
                }
            }

            var builder = new BodyBuilder { HtmlBody = body };

            if (!string.IsNullOrEmpty(file) && File.Exists(file))
            {
                builder.Attachments.Add(file);
            }

            emailMessage.Body = builder.ToMessageBody();

            using var client = new SmtpClient();
            try
            {
                await client.ConnectAsync(smtpServer, port, true);
                await client.AuthenticateAsync(from, password);
                await client.SendAsync(emailMessage);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
