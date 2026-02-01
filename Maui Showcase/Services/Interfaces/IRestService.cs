using Maui_Showcase.MVVM.Model;

namespace Maui_Showcase.Services.Interfaces
{
    public interface IRestService
    {
        #region Token
        public Task SetToken(LoginResponseDto? token);
        public Task<LoginResponseDto?> ViewToken();
        public void ClearToken();

        #endregion

        #region Requests

        public Task<Response> LoginRequest(LoginDTO login);
        public Task<Response> RegisterRequest(RegisterDTO register);

        #endregion
    }
}
