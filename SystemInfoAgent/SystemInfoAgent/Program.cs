using System;
using System.ServiceProcess;
using System.Threading; // <-- Añade este using

namespace SystemInfoAgent
{
    static class Program
    {
        static void Main(string[] args)
        {
            var service = new SystemInfoService();

            if (Environment.UserInteractive)
            {
                // Este objeto nos permitirá mantener el programa vivo
                var stopEvent = new ManualResetEvent(false);

                // Configuramos un manejador para el evento Ctrl+C
                Console.CancelKeyPress += (sender, eventArgs) => {
                    eventArgs.Cancel = true; // Evita que el programa termine bruscamente
                    stopEvent.Set();         // Envía la señal para terminar
                };

                try
                {
                    service.StartConsole(args);
                    Console.WriteLine("Servicio iniciado. Presiona Ctrl+C para detener.");

                    // El programa se quedará esperando aquí hasta que se presione Ctrl+C
                    stopEvent.WaitOne();

                    service.StopConsole();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ocurrió un error crítico al iniciar el servicio:");
                    Console.WriteLine(ex.ToString());
                    Console.WriteLine("Presiona Enter para salir.");
                    Console.ReadLine();
                }
            }
            else
            {
                // Modo de servicio de Windows (sin cambios aquí)
                ServiceBase[] ServicesToRun;
                ServicesToRun = new ServiceBase[] { service };
                ServiceBase.Run(ServicesToRun);
            }
        }
    }
}