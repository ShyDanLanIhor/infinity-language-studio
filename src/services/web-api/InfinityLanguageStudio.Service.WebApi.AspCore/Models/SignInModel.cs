namespace InfinityLanguageStudio.Service.WebApi.AspCore.Models;

public class SignInModel
{
    public virtual string Username { get; set; } = null!;

    public virtual string Password { get; set; } = null!;
}
