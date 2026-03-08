namespace InfinityLanguageStudio.Service.WebApi.AspCore.Models;

public class SignUpModel
{
    public virtual string Username { get; set; } = null!;

    public virtual string Email { get; set; } = null!;

    public virtual string Password { get; set; } = null!;

    public virtual string Role { get; set; } = null!;
}
