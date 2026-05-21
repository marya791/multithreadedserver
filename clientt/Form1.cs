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
using System.Net.Sockets;
using System.Net;


namespace clientt
{
    public partial class Form1 : Form
    {

        string file = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                file = ofd.FileName;

                textBox1.Text = file;
            }
        }

        private  async void button2_Click(object sender, EventArgs e)
        {
            await SendFileToServerAsync();
        }


        private async Task SendFileToServerAsync()
        {
            try
            {
                progressBar1.Value = 0;

                TcpClient client = new TcpClient();

                await client.ConnectAsync("127.0.0.1", 5000);

                NetworkStream ns = client.GetStream();
                byte[] fileData = await Task.Run(() =>
                {
                    return File.ReadAllBytes(file);
                });

                progressBar1.Value = 20;
                await SendFileAsync(ns, fileData);
                progressBar1.Value = 50;
                byte[] compressedData = await ReceiveFileAsync(ns);

                progressBar1.Value = 80;
                await SaveCompressedFileAsync(compressedData);

                progressBar1.Value = 100;

                MessageBox.Show("Done");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

       

        private async Task SendFileAsync(NetworkStream ns, byte[] data)
        {
            byte[] sizeBuffer = BitConverter.GetBytes((long)data.Length);

            await ns.WriteAsync(sizeBuffer, 0, sizeBuffer.Length);

            await ns.WriteAsync(data, 0, data.Length);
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








        private async Task SaveCompressedFileAsync(byte[] data)
        {
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.FileName = "compressed.gz";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                await Task.Run(() =>
                {
                    File.WriteAllBytes(sfd.FileName, data);
                });
            }
        }


    }
}
