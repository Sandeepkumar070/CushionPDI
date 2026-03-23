using Guna.UI2.WinForms;
using System.Management;
using Microsoft.SqlServer;
using Microsoft.Data.SqlClient;

namespace CushionPDI
{
    public partial class Form1 : Form
    {


        private string connectionString =
            "Data Source=LE\\SQLEXPRESS01;Initial Catalog=YMC_DB;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Connect Timeout=0;";
        //"Server=192.168.3.100,1433;User ID=NDR_DBG;Password=Pitech@12345;Encrypt=True;TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();

        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Class-level variable to store barcode input87810-50Q00N1A00011303202615:32AYMC005



        private void guna2TextBox5_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {

                string scannedBarcode = guna2TextBox5.Text.Trim();
                if(scannedBarcode.Length==38)
                {
                    guna2HtmlLabel5.Text = scannedBarcode.Substring(14, 4);
                    guna2HtmlLabel3.Text = scannedBarcode;
                   
                }
                else
                {
                    MessageBox.Show("invalidbarcode");
                }

                


                guna2TextBox5.Clear();

            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            guna2TextBox5.Focus();
            CheckDatabaseConnection();
            CheckScannerStatus();
            guna2TextBox3.Text = DateTime.Now.ToString("dd-MM-yy hh:mm:ss tt");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }




        private async void CheckDatabaseConnection()
        {
            bool isDbConnected = false;

            await Task.Run(() =>
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        isDbConnected = (conn.State == System.Data.ConnectionState.Open);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message); // helps debugging
                    isDbConnected = false;
                }
            });

            if (isDbConnected)
            {
                guna2TextBox1.Text = "Database Connected";
                guna2TextBox1.FillColor = System.Drawing.Color.Lime;
            }
            else
            {
                guna2TextBox1.Text = "Database Disconnected";
                guna2TextBox1.FillColor = System.Drawing.Color.Red;
            }
        }

        private async void CheckScannerStatus()
        {
            bool isConnected = false;

            // TODO: Replace with your actual scanner VID/PID from Device Manager
            string scannerVID = "05E0"; // Example Vendor ID
            string scannerPID = "1200"; // Example Product ID

            await Task.Run(() =>
            {
                try
                {
                    using (var searcher = new ManagementObjectSearcher(@"Select * From Win32_PnPEntity"))
                    {
                        foreach (var device in searcher.Get())
                        {
                            string deviceId = device["PNPDeviceID"]?.ToString() ?? "";
                            if (deviceId.Contains($"VID_{scannerVID}") && deviceId.Contains($"PID_{scannerPID}"))
                            {
                                isConnected = true;
                                break;
                            }
                        }
                    }
                }
                catch { }
            });

            // Update UI
            if (isConnected)
            {
                guna2TextBox2.Text = " Scanner Connected";
                guna2TextBox2.FillColor = System.Drawing.Color.Lime;
            }
            else
            {
                guna2TextBox2.Text = "Scanner Disconnected";
                guna2TextBox2.FillColor = System.Drawing.Color.Red;
            }
        }









    }
}
