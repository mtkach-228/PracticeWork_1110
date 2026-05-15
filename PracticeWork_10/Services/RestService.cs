using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using PracticeWork_10.Models;

namespace PracticeWork_10.Services
{
    // Клас для обходу перевірки SSL-сертифікатів на локальному хості
    public class HttpClientHandlerInsecure : HttpClientHandler
    {
        public HttpClientHandlerInsecure()
        {
            ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
        }
    }

    public class RestService
    {
        // ВАЖЛИВО: Перевір порт (тут 7170). Постав той, на якому запускається твій Swagger/API
        private static readonly HttpClient httpClient = new HttpClient(new HttpClientHandlerInsecure())
        {
            BaseAddress = new Uri("https://localhost:7170/api/")
        };

        // Отримання всіх рослин
        public async Task<List<Plant>> GetPlantsAsync()
        {
            return await httpClient.GetFromJsonAsync<List<Plant>>("Plants");
        }

        // Додавання нової рослини
        public async Task<Plant> CreatePlantAsync(Plant plant)
        {
            using (HttpResponseMessage response = await httpClient.PostAsJsonAsync("Plants", plant))
            {
                return await response.Content.ReadFromJsonAsync<Plant>();
            }
        }
    }
}