using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Server
{
    public partial class Form2 : Form
    {
        string ip = "";
        string port = "";
        public Form2(string _ip, string _port)
        {
            InitializeComponent();
            ip = _ip;
            port = _port;
        }

        static ServerObject server; // сервер
        static Thread listenThread; // потока для прослушивания

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                server = new ServerObject();
                listenThread = new Thread(new ThreadStart(() => server.Listen(ip, port)));
                listenThread.Start(); //старт потока
                label1.Text = "Сервер працює";
            }
            catch (Exception ex)
            {
                server.Disconnect();
                Console.WriteLine(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            server.Disconnect();
            Application.Exit();
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            server.Disconnect();
        }
    }
}
