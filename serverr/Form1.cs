using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;

namespace serverr
{
    public partial class Form1 : Form
    {

        TcpListener server;
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            await StartServerAsync();
        }
        private async Task StartServerAsync()
        {
            server = new TcpListener(IPAddress.Any, 5000);

            server.Start();

            AddMessage("Server Started...");

            while (true)
            {
                TcpClient client = await server.AcceptTcpClientAsync();

                AddMessage("Client Connected");
                _ = HandleClientAsync(client);
            }
        }


        private async Task HandleClientAsync(TcpClient client)
        {
            try
            {
                NetworkStream ns = client.GetStream();
                byte[] fileData = await ReceiveFileAsync(ns);

                AddMessage("File Received");
                byte[] compressedData = CompressFile(fileData);

                AddMessage("File Compressed");

                await SendFileAsync(ns, compressedData);

                AddMessage("Compressed File Sent");

                client.Close();
            }
            catch (Exception ex)
            {
                AddMessage(ex.Message);
            }
        }

        private async Task<byte[]> ReceiveFileAsync(NetworkStream ns)
        {
           
            byte[] sizeBuffer = new byte[8];

            await ns.ReadAsync(sizeBuffer, 0, 8);

            long fileSize = BitConverter.ToInt64(sizeBuffer, 0);

            byte[] data = new byte[fileSize];

            int totalRead = 0;

            while (totalRead < fileSize)
            {
                int read = await ns.ReadAsync(
                    data,
                    totalRead,
                    (int)(fileSize - totalRead));

                totalRead += read;
            }

            return data;
        }


        private async Task SendFileAsync(NetworkStream ns, byte[] data)
        {
           
            byte[] sizeBuffer = BitConverter.GetBytes((long)data.Length);
            await ns.WriteAsync(sizeBuffer, 0, sizeBuffer.Length);
            await ns.WriteAsync(data, 0, data.Length);
        }




        private byte[] CompressFile(byte[] data)
        {
            using (MemoryStream output = new MemoryStream())
            {
                using (GZipStream gzip =
                    new GZipStream(output, CompressionMode.Compress))
                {
                    gzip.Write(data, 0, data.Length);
                }

                return output.ToArray();
            }
        }

       
        private void AddMessage(string msg)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() =>
                {
                    listBox1.Items.Add(msg);
                }));
            }
            else
            {
                listBox1.Items.Add(msg);
            }
        }



    }
}
