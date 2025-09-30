// Clients/ApiClient.cs
using System;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SystemInfoAgent.DTOs;

namespace SystemInfoAgent.Clients
{
    public class ApiClient : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;
        private readonly EventLog _eventLog;

        public ApiClient(string apiUrl, string apiKey, EventLog eventLog)
        {
            _apiUrl = apiUrl;
            _eventLog = eventLog;
            _httpClient = new HttpClient();
            // Descomenta la siguiente línea si tu API local usa API Key
            Console.WriteLine($"Datos a {apiUrl}");
            _httpClient.DefaultRequestHeaders.Add("x-api-key", apiKey);
        }

        public async Task SendMetricsAsync(SystemMetricsPayload payload)
        {
            try
            {
                var jsonPayload = JsonConvert.SerializeObject(payload);
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(_apiUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    var logMessage = $"Datos enviados exitosamente: {jsonPayload}";
                    _eventLog.WriteEntry(logMessage, EventLogEntryType.Information);
                    if (Environment.UserInteractive) Console.WriteLine(logMessage); // <-- AÑADIR ESTO
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    var logMessage = $"Error de API ({response.StatusCode}): {errorContent}";
                    _eventLog.WriteEntry(logMessage, EventLogEntryType.Warning);
                    if (Environment.UserInteractive) Console.WriteLine(logMessage); // <-- Y AÑADIR ESTO
                }
            }
            catch (Exception ex)
            {
                _eventLog.WriteEntry($"Error al enviar datos a la API: {ex.Message}", EventLogEntryType.Error);
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}