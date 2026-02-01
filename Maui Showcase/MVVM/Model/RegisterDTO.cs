namespace Maui_Showcase.MVVM.Model
{
    public class RegisterDTO
    {
        public string Email { get; private set; }
        public string Password { get; private set; }
        public string ConfirmPassword { get; private set; }

        public RegisterDTO(string email, string password, string confirm)
        {
            Email = email;
            Password = password;
            ConfirmPassword = confirm;
        }
    }
}
