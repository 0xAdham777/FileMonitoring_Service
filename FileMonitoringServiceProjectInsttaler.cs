using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.Linq;
using System.ServiceProcess;
using System.Threading.Tasks;

namespace FileMonitoringService
{
    [RunInstaller(true)]
    public partial class FileMonitoringServiceProjectInsttaler : System.Configuration.Install.Installer
    {

        ServiceProcessInstaller serviceProcessInstaller;
        ServiceInstaller serviceInstaller;

        public FileMonitoringServiceProjectInsttaler()
        {
            InitializeComponent();


            serviceProcessInstaller = new ServiceProcessInstaller
            {
                Account = ServiceAccount.LocalSystem
            };


            serviceInstaller = new ServiceInstaller
            {
                ServiceName = "FileMonitoringService",
                DisplayName = "File Monitoring Service",
                StartType = ServiceStartMode.Automatic,
                Description = "This is my file monitoring service.",
                ServicesDependedOn = new string[] { "RpcSs", "EventLog", "LanmanWorkstation" }
            };


            Installers.Add(serviceProcessInstaller);
            Installers.Add(serviceInstaller);

        }
    }
}
