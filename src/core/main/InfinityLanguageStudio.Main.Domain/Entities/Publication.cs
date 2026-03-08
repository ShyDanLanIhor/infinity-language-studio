namespace InfinityLanguageStudio.Main.Domain.Entities;

public class Publication :
    Message
{
    public virtual DateTime PublishedDateTime { get; set; }
}
