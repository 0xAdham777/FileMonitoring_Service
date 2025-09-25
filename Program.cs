using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace FileMonitoringService
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {
        
                // This If You Dont Want Debugin Mode  
                        //    ServiceBase[] ServicesToRun;
                        //    ServicesToRun = new ServiceBase[]
                        //    {
                        //        new FileMonitoringService()
                        //    };
                        //    ServiceBase.Run(ServicesToRun);


            if (System.Environment.UserInteractive)
            {
                // Run As Windows Service With Debgung Mode And Console
                Console.WriteLine("Runnig In Console Mode ...");
                FileMonitoringService fileMonitoringService = new FileMonitoringService();
                fileMonitoringService.StartInConsole();

            }
            else
            {
                // Run As Windows Service With Out Debgung Mode And Console
                ServiceBase[] ServicesToRun;
                ServicesToRun = new ServiceBase[]
                {
                     new FileMonitoringService()
                };
                ServiceBase.Run(ServicesToRun);
            }



        }
    }
}
