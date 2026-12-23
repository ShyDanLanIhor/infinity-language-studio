namespace InfinityLanguageStudio.Service.WebApi.AspCore.Models;

public class CreateUserByRoleModel :
    SignUpModel
{
    public virtual string Role { get; set; } = null!;
}
