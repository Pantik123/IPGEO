using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace IpGeo.APIsCore
{
    public interface iRequest
    {
        Task<string> GetDataAsync<T>(string url, string param1, string value1, string param2, string value2, string param3, string value3);
    }

    public class Requst : iRequest
    {
        private readonly HttpClient _httpClient;

        public Requst()
        {
            _httpClient = new HttpClient();
        }

        public async Task<string> GetDataAsync<T>(string url, string param1, string value1, string param2 = "", string value2 = "", string param3 = "", string value3 = "")
        {
            string requestUri = $"{url}?{param1}={value1}" + "&" + $"&{param2}={value2}" + "&" + $"&{param3}={value3}";
            try
            {
                
                var response = await _httpClient.GetAsync(requestUri);

                // Если запрос успешен (response.IsSuccessStatusCode), можно прочитать ответ и вернуть его как строку
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return content;
                }
                else
                {
                    // Handle non-successful response (e.g., log the status code)
                    File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Error API " + requestUri + " : " + response.StatusCode + "\n");
                    MessageBox.Show("Error API " + requestUri + " : " + response.StatusCode);

                    // Throw the caught exception to inform the calling code
                    throw new HttpRequestException($"Error API {requestUri} : {response.StatusCode}");
                }

            }
            catch (Exception ex)
            {
                // Обработка ошибок, например, логирование
                File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Error API " + requestUri + " : " + ex.Message+"\n");
                //MessageBox.Show("Error API " + requestUri + " : " + ex.Message);

                // Rethrow the caught exception
                throw;
            }
        }
    }



}
