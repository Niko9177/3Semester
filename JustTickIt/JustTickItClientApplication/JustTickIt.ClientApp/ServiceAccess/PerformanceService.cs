using System;
using System.Text;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;
using JustTickIt.ClientApp.DTO;


namespace JustTickIt.ClientApp.Service
{
    public class PerformanceService
    {
        //HttpClient bruges til at kommunikere med API'en
        private readonly HttpClient _httpClient;

        public PerformanceService()
        {
            _httpClient = new HttpClient();

            //Base URL til vores REST API
            _httpClient.BaseAddress = new Uri("https://localhost:7126/api/");
        }

        //Sender en POST request til API'en for at oprette en ny forestilling
        public async Task CreatePerformance(PerformanceDTO dto)
        {


            // Konverterer DTO objektet til JSON (serialisering)
            var json = JsonConvert.SerializeObject(dto);

            // Pakker JSON-strengen ind i HTTP content med korrekt encoding og content-type
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            //Sender DTO som JSON til endpointed /performances i API'en
            var response = await _httpClient.PostAsync("performances", content);

            //Læser eventuel fejltekst fra API'en
            var errorText = await response.Content.ReadAsStringAsync();

            //Tjekker om request lykkedes
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"API fejl: {response.StatusCode} - {errorText}");
            }
        }
    }
}
