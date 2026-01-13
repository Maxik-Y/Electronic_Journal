using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Mail;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading;
using System.Net.Sockets;

namespace Client
{
    public partial class Form1 : Form
    {
        string allowedCharacters = @"^[a-zA-Z0-9_!@#$%^&*()-+=\[\]{};:'""<>,.?/\\|]*$";
        string emailCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789@.-_";

        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (textBox1.Text.Length < 20 || e.KeyChar == (char)Keys.Back)
            {
                if ((e.KeyChar >= '0' && e.KeyChar <= '9') || (e.KeyChar >= 'a' && e.KeyChar <= 'z') || e.KeyChar == '_' || e.KeyChar == (char)Keys.Back || Control.ModifierKeys == Keys.Control)
                {

                }
                else
                {
                    e.Handled = true;
                }
            }
            else
            {
                e.Handled = true;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (textBox2.Text.Length < 20 || e.KeyChar == (char)Keys.Back)
            {
                if (Regex.IsMatch(e.KeyChar.ToString(), allowedCharacters) || e.KeyChar == (char)Keys.Back || Control.ModifierKeys == Keys.Control)
                {

                }
                else
                {
                    e.Handled = true;
                }
            }
            else
            {
                e.Handled = true;
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (textBox3.Text.Length < 20 || e.KeyChar == (char)Keys.Back)
            {
                if ((e.KeyChar >= '0' && e.KeyChar <= '9') || (e.KeyChar >= 'a' && e.KeyChar <= 'z') || e.KeyChar == '_' || e.KeyChar == (char)Keys.Back || Control.ModifierKeys == Keys.Control)
                {

                }
                else
                {
                    e.Handled = true;
                }
            }
            else
            {
                e.Handled = true;
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (textBox4.Text.Length < 20 || e.KeyChar == (char)Keys.Back)
            {
                if (Regex.IsMatch(e.KeyChar.ToString(), allowedCharacters) || e.KeyChar == (char)Keys.Back || Control.ModifierKeys == Keys.Control)
                {

                }
                else
                {
                    e.Handled = true;
                }
            }
            else
            {
                e.Handled = true;
            }
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (textBox5.Text.Length < 20 || e.KeyChar == (char)Keys.Back)
            {
                if (Regex.IsMatch(e.KeyChar.ToString(), allowedCharacters) || e.KeyChar == (char)Keys.Back || Control.ModifierKeys == Keys.Control)
                {

                }
                else
                {
                    e.Handled = true;
                }
            }
            else
            {
                e.Handled = true;
            }
        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (textBox6.Text.Length < 30 || e.KeyChar == (char)Keys.Back)
            {
                if (emailCharacters.Contains(e.KeyChar) || e.KeyChar == (char)Keys.Back || Control.ModifierKeys == Keys.Control)
                {

                }
                else
                {
                    e.Handled = true;
                }
            }
            else
            {
                e.Handled = true;
            }
        }

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (textBox7.Text.Length < 6 || e.KeyChar == (char)Keys.Back)
            {
                if ((e.KeyChar >= '0' && e.KeyChar <= '9') || e.KeyChar == (char)Keys.Back || Control.ModifierKeys == Keys.Control)
                {

                }
                else
                {
                    e.Handled = true;
                }
            }
            else
            {
                e.Handled = true;
            }
        }

        string email;
        int key;
        string emailPattern = @"^[a-zA-Z0-9!#$%&'*+/=?^_`{|}~.-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

        private void button2_Click(object sender, EventArgs e)
        {
            email = textBox6.Text;
            if (email.Length >= 15 && Regex.IsMatch(email, emailPattern))
            {
                SendEmail(GetUserName(), GetPassword());
            }
            else
            {
                MessageBox.Show("Такої пошти не існує!", "Попередження!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox6.Text = "";
            }
        }

        public void SendEmail(string fromAddress, string password)
        {
            SmtpClient email = new SmtpClient
            {
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                EnableSsl = true,
                Host = "smtp.gmail.com",
                Port = 587,
                Credentials = new NetworkCredential(fromAddress, password)
            };
            string subject = "Код підтвердження";
            try
            {
                Random rnd = new Random();
                string temp = "";
                for (int i = 0; i < 6; i++)
                {
                    temp += rnd.Next(0, 10);
                }
                key = Convert.ToInt32(temp);
                string body = "Ваш код підтвердження: " + key + ".";
                email.Send(fromAddress, ToAddress(), subject, body);
                MessageBox.Show("Код надіслано.", "Увага!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SmtpException e)
            {
                MessageBox.Show(e.Message, "Попередження!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public string GetUserName()
        {
            return "yuriev.m20@cf.dnu.dp.ua";
        }

        public string GetPassword()
        {
            return "pyyvsnydtsjdljwm";
        }

        public string ToAddress()
        {
            return email;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox3.Text.Length >= 5)
            {
                if (textBox4.Text.Length >= 8)
                {
                    if (textBox4.Text == textBox5.Text)
                    {
                        if (Convert.ToInt32(textBox7.Text) == key)
                        {
                            string message = "registration!" + textBox3.Text + ";" + textBox4.Text;
                            byte[] data = Encoding.Unicode.GetBytes(message);
                            MyStream.GetMyStream().Write(data, 0, data.Length);

                            StringBuilder builder = new StringBuilder();
                            int bytes = 0;

                            while (message != "successful_registration!" && message != "failed_registration!")
                            {
                                do
                                {
                                    bytes = MyStream.GetMyStream().Read(data, 0, data.Length);
                                    builder.Append(Encoding.Unicode.GetString(data, 0, bytes));
                                }
                                while (MyStream.GetMyStream().DataAvailable);
                                message = builder.ToString();
                                builder.Clear();
                            }
                            if (message == "successful_registration!")
                            {
                                MessageBox.Show("Ваш обліковий запис було створено!", "Успіх!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                panel1.Visible = false;
                                panel2.Visible = true;
                                textBox3.Text = "";
                                textBox4.Text = "";
                                textBox5.Text = "";
                                textBox6.Text = "";
                                textBox7.Text = "";
                            }
                            else
                            {
                                MessageBox.Show("Такий логін вже існує!", "Попередження!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                textBox3.Text = "";
                            }
                        }
                        else
                        {
                            MessageBox.Show("Помилковий код!", "Попередження!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Помилковий повтор паролю!", "Попередження!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Помилковий пароль!", "Попередження!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Помилковий логін!", "Попередження!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        string ip;
        string port;
        //static TcpClient client;
        //static NetworkStream stream;

        private void button4_Click(object sender, EventArgs e)
        {
            ip = textBox8.Text;
            port = textBox9.Text;

            //client = new TcpClient();
            try
            {
                //client.Connect(ip, Convert.ToInt32(port)); //подключение клиента
                //stream = client.GetStream(); // получаем поток
                MyStream.SetMyStream(ip, port);
                MessageBox.Show("Ви успішно приєдналися до сервера!", "Успіх!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                panel3.Visible = false;
                panel2.Visible = false;
                panel1.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string message = "login_in!" + textBox1.Text + ";" + textBox2.Text;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);

            StringBuilder builder = new StringBuilder();
            int bytes = 0;

            while (message != "successful_login_in!" && message != "failed_login_in!")
            {
                do
                {
                    bytes = MyStream.GetMyStream().Read(data, 0, data.Length);
                    builder.Append(Encoding.Unicode.GetString(data, 0, bytes));
                }
                while (MyStream.GetMyStream().DataAvailable);
                message = builder.ToString();
                builder.Clear();
            }
            if (message == "successful_login_in!")
            {
                MessageBox.Show("Ви успішно ввійшли в обліковий запис!", "Успіх!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Form2 frm2 = new Form2(textBox1.Text);
                this.Hide();
                frm2.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Такого користувача не існує!", "Попередження!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Text = "";
                textBox2.Text = "";
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
            panel2.Visible = true;
            textBox1.Text = "";
            textBox2.Text = "";
        }

        private void label11_Click(object sender, EventArgs e)
        {
            panel1.Visible = true;
            panel2.Visible = false;
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            textBox7.Text = "";
        }
    }
}
