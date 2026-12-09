using System.Net;
using System.Net.Mail;
using System.Text;

namespace Mail
{
    public partial class Mail : Form
    {
        public Mail()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }





        private void btnFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn tệp đính kèm";
                ofd.Filter = "Tất cả tệp (*.*)|*.*|Văn bản & Tài liệu (*.txt;*.pdf;*.docx)|*.txt;*.pdf;*.docx|Hình ảnh (*.png;*.jpg)|*.png;*.jpg";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtFile.Text = ofd.FileName;
                }
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string fromEmail = txtFrom.Text.Trim();
            string appPassword = txtPassword.Text.Trim().Replace(" ", "");
            string toEmail = txtTo.Text.Trim();
            string subject = txtSubject.Text.Trim();
            string body = rtbContent.Text;
            string attachmentPath = txtFile.Text.Trim();

            if (string.IsNullOrEmpty(fromEmail) || string.IsNullOrEmpty(appPassword))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ Gmail và App Password (16 ký tự)!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(toEmail))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ email người nhận!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(attachmentPath) && !File.Exists(attachmentPath))
            {
                MessageBox.Show("Tệp đính kèm không tồn tại trên máy!",
                    "Lỗi tệp tin", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                btnSend.Enabled = false;
                btnSend.Text = "Đang gửi...";

                await Task.Run(() => SendEmailViaGmail(fromEmail, appPassword, toEmail, subject, body, attachmentPath));

                MessageBox.Show("Gửi email thành công!", "Hoàn tất",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SmtpException smtpEx)
            {
                MessageBox.Show("Lỗi SMTP khi gửi mail:\n" + smtpEx.Message,
                    "Lỗi gửi mail", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSend.Enabled = true;
                btnSend.Text = "Gửi";
            }
        }

        private void SendEmailViaGmail(string fromEmail, string appPassword, string toEmail,
            string subject, string body, string attachmentPath)
        {
            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(fromEmail, fromEmail, Encoding.UTF8);
                mail.To.Add(toEmail);

               
                mail.Subject = subject;
                mail.SubjectEncoding = Encoding.UTF8;
                mail.Body = body;
                mail.BodyEncoding = Encoding.UTF8;
                mail.IsBodyHtml = false;

                if (!string.IsNullOrEmpty(attachmentPath))
                {
                    mail.Attachments.Add(new Attachment(attachmentPath));
                }

                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.EnableSsl = true;
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new NetworkCredential(fromEmail, appPassword);
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtp.Send(mail);
                }
            }
        }
    }
}
