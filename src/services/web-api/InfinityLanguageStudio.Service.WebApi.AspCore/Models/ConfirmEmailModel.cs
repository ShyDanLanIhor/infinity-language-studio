namespace InfinityLanguageStudio.Service.WebApi.AspCore.Models;

public class ConfirmEmailModel
{
    public virtual string Email { get; set; } = null!;

    public virtual string Token { get; set; } = null!;
}
