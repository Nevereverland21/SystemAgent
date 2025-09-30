using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.ServiceProcess;
using System.Timers;
using SystemInfoAgent.Clients;
using SystemInfoAgent.Collectors;
using SystemInfoAgent.DTOs;

namespace SystemInfoAgent
{
    public partial class SystemInfoService : ServiceBase
    {
        private Timer _timer;
        private ApiClient _apiClient;
        private List<IMetricCollector> _collectors;
        private readonly string _hostname;

        public SystemInfoService()
        {
            InitializeComponent();
            _hostname = Dns.GetHostName();

            this.EventLog.Source = "SystemInfoAgent";
            this.EventLog.Log = "Application";

            if (!EventLog.SourceExists(this.EventLog.Source))
            {
                EventLog.CreateEventSource(this.EventLog.Source, this.EventLog.Log);
            }
        }
        public void StartConsole(string[] args)
        {
            Console.WriteLine("Iniciando servicio en modo de depuración...");
            this.OnStart(args);
            Console.WriteLine("Servicio iniciado. La recolección de métricas se está ejecutando en segundo plano.");
        }

        public void StopConsole()
        {
            Console.WriteLine("Deteniendo el servicio...");
            this.OnStop();
            Console.WriteLine("Servicio detenido. Recursos liberados.");
        }
        protected override void OnStart(string[] args)
        {
            try
            {
                // --- Configuración ---
                var apiUrl = ConfigurationManager.AppSettings["ApiGatewayUrl"];
                var apiKey = ConfigurationManager.AppSettings["ApiKey"];
                var interval = int.Parse(ConfigurationManager.AppSettings["CollectionIntervalSeconds"]) * 1000;

                // 1. Inicializa el cliente de la API
                _apiClient = new ApiClient(apiUrl, apiKey, this.EventLog);

                // 2. Inicializa todos los recolectores de métricas
                _collectors = new List<IMetricCollector>
                {
                    new CpuMetricCollector(),
                    new RamMetricCollector(),
                    new OsMetricCollector()
                    // nuevas metricas
                };

                // 3. Configura y arranca el Timer
                _timer = new Timer(interval) { AutoReset = true };
                _timer.Elapsed += OnTimerElapsed;
                _timer.Enabled = true;

                EventLog.WriteEntry("Servicio de System Info Agent iniciado correctamente.", EventLogEntryType.Information);
            }
            catch (Exception ex)
            {
                EventLog.WriteEntry($"Error crítico al iniciar el servicio: {ex.Message}", EventLogEntryType.Error);
                this.Stop();
            }
        }

        private async void OnTimerElapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                // 1. Prepara el payload base
                var payload = new SystemMetricsPayload
                {
                    Hostname = _hostname
                };

                // 2. Ejecuta todos los recolectores
                foreach (var collector in _collectors)
                {
                    collector.Collect(payload);
                }

                // 3. Envía los datos a la API
                await _apiClient.SendMetricsAsync(payload);
            }
            catch (Exception ex)
            {
                EventLog.WriteEntry($"Error en el ciclo de recolección/envío: {ex.Message}", EventLogEntryType.Error);
            }
        }

        protected override void OnStop()
        {
            _timer?.Stop();
            _timer?.Dispose();
            _apiClient?.Dispose();

            // Liberar recursos de recolectores que lo necesiten (como el de CPU)
            foreach (var collector in _collectors.OfType<IDisposable>())
            {
                collector.Dispose();
            }

            EventLog.WriteEntry("Servicio de System Info Agent detenido.", EventLogEntryType.Information);
        }
    }
}