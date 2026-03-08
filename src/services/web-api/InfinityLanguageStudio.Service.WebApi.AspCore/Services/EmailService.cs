using InfinityLanguageStudio.Host.Shared;
using InfinityLanguageStudio.Service.WebApi.AspCore.Services.IServices;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.Entities.Requests;
using System.Net;
using System.Net.Mail;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Services;

public class EmailService :
    IEmailService
{
    private static string DefaultHost = Environment.GetEnvironmentVariable(HostConfig.Environment.Variable.DefaultSmtpClient.Host.EnvVarName) ?? "smtp.gmail.com";

    private static int DefaultPort = int.Parse(Environment.GetEnvironmentVariable(HostConfig.Environment.Variable.DefaultSmtpClient.Port.EnvVarName) ?? "587");

    private static string DefaultUserName = Environment.GetEnvironmentVariable(HostConfig.Environment.Variable.DefaultSmtpClient.UserName.EnvVarName) ?? "mock@gmail.com";

    private static string DefaultPassword = Environment.GetEnvironmentVariable(HostConfig.Environment.Variable.DefaultSmtpClient.Password.EnvVarName) ?? "password";

    private SmtpClient _smtpClient = new SmtpClient(DefaultHost, DefaultPort)
    {
        EnableSsl = true,
        Credentials = new NetworkCredential(DefaultUserName, DefaultPassword)
    };

    public async Task<IRunOutcome> SendAsync(DataRequest<IEmailService.CustomModel.Send> request)
    {
        var data = request.Data;

        if (Environment.GetEnvironmentVariable(HostConfig.Environment.Variable.App.State.EnvVarName) is HostConfig.Environment.Variable.App.State.PossibleValues.Mock)
        {
            return SuccessOutres.WithMessage($@"App state is ""{HostConfig.Environment.Variable.App.State.PossibleValues.Mock}""");
        }

        try
        {
            MailMessage message = new MailMessage
            {
                From = new MailAddress(DefaultUserName),
                IsBodyHtml = true,
                Subject = data.Subject,
                Body = data.Body,
            };

            foreach (string recipient in data.Recipients)
            {
                var address = new MailAddress(recipient);

                message.To.Add(address);
            }

            await _smtpClient.SendMailAsync(message);

            return SuccessOutres.Empty();
        }
        catch (Exception ex)
        {
            return SuccessOutres.WithMessage(ex.Message);
        }
    }
}
