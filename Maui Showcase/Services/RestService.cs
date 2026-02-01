using Maui_Showcase.MVVM.Model;
using Maui_Showcase.Services.Interfaces;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json;

namespace Maui_Showcase.Services
{
    public class RestService : IRestService
    {
        private HttpClient Client { get; set; }

        public RestService()
        {
            Client = new HttpClient(RestService.GetInsecureHandler())
            {
                BaseAddress = new Uri("https://192.168.100.230:7299/")
            };
        }

        #region BearerToken

        public async Task SetToken(LoginResponseDto? token)
        {
            if (token != null)
            {
                await SecureStorage.Default.SetAsync("oauth_token", JsonConvert.SerializeObject(token));
            }
        }

        public async Task<LoginResponseDto?> ViewToken()
        {
            var token = await SecureStorage.Default.GetAsync("oauth_token");

            return !String.IsNullOrWhiteSpace(token) ? JsonConvert.DeserializeObject<LoginResponseDto>(token) : null;
        }

        public void ClearToken()
        {
            SecureStorage.Default.Remove("oauth_token");
        }

        #endregion

        #region Requisicoes

        public static HttpClientHandler GetInsecureHandler()
        {
            HttpClientHandler handler = new()
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) =>
                {
                    if (cert!.Issuer.Equals("CN=localhost"))
                        return true;
                    return errors == System.Net.Security.SslPolicyErrors.None;
                }
            };
            return handler;
        }

        public async Task<Response> LoginRequest(LoginDTO login)
        {
            var content = new StringContent(JsonConvert.SerializeObject(login), Encoding.UTF8, "application/json");

            HttpResponseMessage response = await Client.PostAsync(Client.BaseAddress + "login", content);

            var respondeDecoded = await response.Content.ReadAsStringAsync();

            Response actualResponse = new(statusCode: Convert.ToInt32(response.StatusCode), statusMessage: respondeDecoded, status: response.ReasonPhrase ?? "");

            if (response.IsSuccessStatusCode)
            {
                LoginResponseDto? loginResponse = JsonConvert.DeserializeObject<LoginResponseDto>(respondeDecoded);
                await SetToken(loginResponse);
            }

            return actualResponse;
        }

        public async Task<Response> RegisterRequest(RegisterDTO register)
        {
            var content = new StringContent(JsonConvert.SerializeObject(register), Encoding.UTF8, "application/json");

            HttpResponseMessage response = await Client.PostAsync(Client.BaseAddress + "register", content);

            var responseDecoded = await response.Content.ReadAsStringAsync();

            Response actualResponse = new(statusCode: Convert.ToInt32(response.StatusCode), statusMessage: responseDecoded, status: response.ReasonPhrase ?? "");

            return actualResponse;
        }

        #endregion
    }
}
