namespace Maui_Showcase.MVVM.Model
{
    public class LoginDTO
    {
        public string Email { get; private set; }
        public string Password { get; private set; }

        public LoginDTO(string email, string password)
        {
            Email = email;
            Password = password;
        }
    }
}
