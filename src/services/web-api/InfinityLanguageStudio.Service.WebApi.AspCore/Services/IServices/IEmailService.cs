using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Entities.Requests;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Services.IServices;

public interface IEmailService
{
    public Task<IRunOutcome> SendAsync(DataRequest<CustomModel.Send> request);

    public static class CustomModel
    {
        public class Send
        {
            public ICollection<string> Recipients { get; set; } = new List<string>();

            public string Subject { get; set; } = string.Empty;

            public string Body { get; set; } = string.Empty;
        }
    }
}
