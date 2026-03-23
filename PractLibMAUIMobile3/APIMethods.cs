using Newtonsoft.Json;
using System.Text;

namespace PractLibMAUIMobile3.Services;

public class APIMethods
{
    // Создаем статичный экземпляр HttpClient
    private static readonly HttpClient _httpClient = new HttpClient(new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    });

    // Задаем базовый адрес для доступа к API
    
    private static readonly string _apiBaseUrl = "https://192.168.1.88:7072/";

    // Метод GET для получения списка
    public static async Task<T> Get<T>(string endPoint)
    {
        var response = await _httpClient.GetAsync(_apiBaseUrl + endPoint);

        if (!response.IsSuccessStatusCode)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                throw new HttpRequestException($"Ошибка 404. Данные не обнаружены GET: {_apiBaseUrl}{endPoint}");
            }
            var error = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Неизвестная ошибка. Обратитесь к администратору\n{error}");
        }

        var content = await response.Content.ReadAsStringAsync();
        var data = JsonConvert.DeserializeObject<T>(content);
        return data;
    }

    // Метод GET по ID
    public static async Task<T> GetById<T>(int id, string endPoint)
    {
        var response = await _httpClient.GetAsync(_apiBaseUrl + endPoint + "/" + id.ToString());

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                if (string.IsNullOrEmpty(error))
                    throw new HttpRequestException($"Ошибка 404. Данные не обнаружены GETID: {_apiBaseUrl}{endPoint}/{id}");
                else
                    throw new HttpRequestException(error);
            }
            throw new HttpRequestException($"Неизвестная ошибка. Обратитесь к администратору\n{error}");
        }

        var content = await response.Content.ReadAsStringAsync();
        var data = JsonConvert.DeserializeObject<T>(content);
        return data;
    }

    // Метод POST для добавления
    public static async Task<string> Post<T>(T body, string endPoint)
    {
        var json = JsonConvert.SerializeObject(body);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync(_apiBaseUrl + endPoint, content);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                throw new HttpRequestException($"Ошибка 404. Данные не обнаружены\n{error}");
            }
            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                throw new HttpRequestException(error);
            }
            throw new HttpRequestException($"Неизвестная ошибка. Обратитесь к администратору\n{error}");
        }

        return response.ToString();
    }

    // Метод PUT для обновления
    public static async Task<string> Put<T>(T body, int id, string endPoint)
    {
        var json = JsonConvert.SerializeObject(body);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync(_apiBaseUrl + endPoint + "/" + id.ToString(), content);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                throw new HttpRequestException($"Ошибка 404. Данные не обнаружены\n{error}");
            }
            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                throw new HttpRequestException(error);
            }
            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                throw new HttpRequestException(error);
            }
            throw new HttpRequestException($"Неизвестная ошибка. Обратитесь к администратору\n{error}");
        }

        return response.ToString();
    }

    // Метод DELETE для удаления
    public static async Task<string> Delete(int id, string endPoint)
    {
        var response = await _httpClient.DeleteAsync(_apiBaseUrl + endPoint + "/" + id.ToString());

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Ошибка удаления данных\n{error}");
        }

        return response.ToString();
    }
}