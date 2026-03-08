namespace InfinityLanguageStudio.Service.WebApi.AspCore.Models;

public class CurrentUserModel
{
    public string Id { get; set; } = null!;

    public string? UserName { get; set; }

    public string? Email { get; set; }

    public IEnumerable<string> Roles { get; set; } = [];
}
