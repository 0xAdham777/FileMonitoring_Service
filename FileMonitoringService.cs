using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Configuration;

namespace FileMonitoringService
{
    public partial class FileMonitoringService : ServiceBase
    {


        public FileSystemWatcher FileWatcher;
        public string SourceFolderPath;
        public string DestinationFolderPath;
        public string LogsFolderPath;



        public FileMonitoringService()
        {
            InitializeComponent();


            SourceFolderPath = ConfigurationManager.AppSettings["SourceFolder"];
            DestinationFolderPath = ConfigurationManager.AppSettings["DestinationFolder"];
            LogsFolderPath = ConfigurationManager.AppSettings["LogFolder"];

            // Handle missing or empty configuration values
            if (string.IsNullOrWhiteSpace(SourceFolderPath))
            {
                SourceFolderPath = @"C:\FileMonitoring\Source"; // Default source folder
                SetLog("SourceFolder is missing in App.config. Using default: " + SourceFolderPath);
            }

            if (string.IsNullOrWhiteSpace(DestinationFolderPath))
            {
                DestinationFolderPath = @"C:\FileMonitoring\Destination"; // Default destination folder
                SetLog("DestinationFolder is missing in App.config. Using default: " + DestinationFolderPath);
            }

            if (string.IsNullOrWhiteSpace(LogsFolderPath))
            {
                LogsFolderPath = @"C:\FileMonitoring\Logs"; // Default log folder
                SetLog("LogFolder is missing in App.config. Using default: " + LogsFolderPath);
            }

            // Ensure directories exist
            Directory.CreateDirectory(SourceFolderPath);
            Directory.CreateDirectory(DestinationFolderPath);
            Directory.CreateDirectory(LogsFolderPath);

        }

        protected override void OnStart(string[] args)
        {
            SetLog("Service Started.");

            // Initialize FileSystemWatcher
            FileWatcher = new FileSystemWatcher
            {
                Path = SourceFolderPath,
                Filter = "*.*",
                EnableRaisingEvents = true,
                IncludeSubdirectories = false
            };


            FileWatcher.Created += OnFileCreated;
            SetLog("File monitoring started on folder: " + SourceFolderPath);

        }

        private void OnFileCreated(object sender, FileSystemEventArgs e)
        {
            try
            {
                // Log file creation
                SetLog($"File detected: {e.FullPath}");

                // Generate GUID and prepare new file name
                string newFileName = $"{Guid.NewGuid()}{Path.GetExtension(e.Name)}";
                string destinationFile = Path.Combine(DestinationFolderPath, newFileName);

                // Move and rename the file
                File.Move(e.FullPath, destinationFile);

                // Log success
                SetLog($"File moved: {e.FullPath} -> {destinationFile}");
            }
            catch (Exception ex)
            {
                SetLog($"Error processing file: {e.FullPath}. Exception: {ex.Message}");
            }

        }

        protected override void OnStop()
        {
            FileWatcher.EnableRaisingEvents = false;
            FileWatcher.Dispose();
            SetLog("Service Stopped.");
        }


        public void SetLog(string Message)
        {
            string logFilePath = Path.Combine(LogsFolderPath, "ServiceLog.txt");
            string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {Message}\n";

            File.AppendAllText(logFilePath, logMessage);

            // Output to console if running in debug mode
            if (Environment.UserInteractive)
            {
                Console.WriteLine(logMessage);
            }
        }


        public void StartInConsole()
        {
            OnStart(null);
            Console.WriteLine("Press Enter to stop the service...");
            Console.ReadLine();

            OnStop();

        }

    }
}
