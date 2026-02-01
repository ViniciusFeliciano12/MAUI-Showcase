namespace Maui_Showcase.MVVM.Model
{
    public class LoginResponseDto
    {
        public string Token { get; private set; }
        public DateTime? Expiration { get; private set; }

        public LoginResponseDto(string token, DateTime expiration)
        {
            Token = token;
            Expiration = expiration;
        }
    }
}
