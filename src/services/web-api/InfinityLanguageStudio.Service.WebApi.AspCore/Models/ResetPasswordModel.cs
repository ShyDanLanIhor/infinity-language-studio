namespace InfinityLanguageStudio.Service.WebApi.AspCore.Models;

public class ResetPasswordModel
{
    public string UserId { get; set; } = null!;

    public string Token { get; set; } = null!;

    public string Password { get; set; } = null!;
}
