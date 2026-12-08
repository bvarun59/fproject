
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.ServiceProcess;
using System.Timers;
using System.Threading;

namespace OpsDesk.Worker
{
    public partial class Service1 : ServiceBase
    {
        private System.Timers.Timer workerTimer;
        private int isProcessing = 0;

        private readonly string logDirectory =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                "OpsDesk",
                "Logs");

        private string LogFile
        {
            get { return Path.Combine(logDirectory, "Worker.log"); }
        }

        public Service1()
        {
            InitializeComponent();
            ServiceName = "OpsDeskWorker";
        }

        protected override void OnStart(string[] args)
        {
            WriteLog("OpsDesk Worker Started");

            workerTimer = new System.Timers.Timer(60000);
            workerTimer.Elapsed += ProcessTickets;
            workerTimer.AutoReset = true;
            workerTimer.Start();

            WriteLog("Worker scheduled. Interval: 60 seconds");
        }

        private void ProcessTickets(object sender, ElapsedEventArgs e)
        {
            if (Interlocked.Exchange(ref isProcessing, 1) == 1)
                return;

            try
            {
                string connectionString =
                    ConfigurationManager.ConnectionStrings[
                        "OpsDeskConnection"].ConnectionString;

                using (SqlConnection connection =
                       new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query =
                        "SELECT COUNT(*) FROM dbo.Tickets WHERE Status = 'Open'";

                    using (SqlCommand command =
                           new SqlCommand(query, connection))
                    {
                        int count = (int)command.ExecuteScalar();
                        WriteLog("Pending Open Tickets: " + count);
                    }
                }
            }
            catch (Exception ex)
            {
                WriteLog("ERROR: " + ex.Message);
            }
            finally
            {
                Interlocked.Exchange(ref isProcessing, 0);
            }
        }

        private void WriteLog(string message)
        {
            try
            {
                Directory.CreateDirectory(logDirectory);

                File.AppendAllText(
                    LogFile,
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    + " - " + message + Environment.NewLine);
            }
            catch
            {
                // Prevent logging failures from crashing the service.
            }
        }

        protected override void OnStop()
        {
            if (workerTimer != null)
            {
                workerTimer.Stop();
                workerTimer.Dispose();
                workerTimer = null;
            }

            WriteLog("OpsDesk Worker Stopped");
        }
    }
}
