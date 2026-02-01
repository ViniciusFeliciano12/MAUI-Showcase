namespace TodoApi.Models;

public record RegisterDTO(string Email, string Password, string ConfirmPassword);