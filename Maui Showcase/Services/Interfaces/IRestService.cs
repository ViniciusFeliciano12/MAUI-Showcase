using Maui_Showcase.MVVM.Model;

namespace Maui_Showcase.Services.Interfaces
{
    public interface IRestService
    {
        public Task<Response> LoginRequest(LoginDTO login);
        public Task<Response> RegisterRequest(RegisterDTO register);
    }
}
