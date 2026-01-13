using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Client
{
    class MyStream
    {
        private static TcpClient client;
        private static NetworkStream stream;

        public static void SetMyStream(string ip, string port)
        {
            client = new TcpClient();
            client.Connect(ip, Convert.ToInt32(port));
            stream = client.GetStream();
        }

        public static NetworkStream GetMyStream()
        {
            return stream;
        }

        public static void Disconnect()
        {
            if (stream != null)
                stream.Close();
            if (client != null)
                client.Close();
            Environment.Exit(0);
        }
    }
}
