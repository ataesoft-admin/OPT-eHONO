using ApsExternPortal.ApsWeb;
using eHONO.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;

namespace eHONO.Services
{
    public class ApsEmailSender : IEmailSender<ApplicationUser>
    {
        //private QueryHttpService _ApsQueryService = null;
        private readonly AppQueryService _AppQueryService;

        public ApsEmailSender(AppQueryService appQueryService)
        {
            //ApsConnectionString aspConnectionString = new ApsConnectionString(configuration.GetConnectionString("AvanteamConnection") ?? "");
            //_ApsQueryService = aspConnectionString.BuildQueryHttpService();
            _AppQueryService = appQueryService;
        }

        public Task SendConfirmationLinkAsync(ApplicationUser user, string email, string confirmationLink)
        {
            //TODO
            return Task.CompletedTask;
            //throw new NotImplementedException();
        }

        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            System.Diagnostics.Debug.WriteLine("SendEmailAsync({{email}}, {{subject}},        {{htmlMessage}})");
            bool b = _AppQueryService.SendEmailAsync(email, subject, htmlMessage).Result;
            return Task.CompletedTask;
            //throw new NotImplementedException();
        }

        public Task SendPasswordResetCodeAsync(ApplicationUser user, string email, string resetCode)
        {
            //TODO
            return Task.CompletedTask;
            //throw new NotImplementedException();
        }

        public Task SendPasswordResetLinkAsync(ApplicationUser user, string email, string resetLink)
        {
            //TODO
            return Task.CompletedTask;
            //throw new NotImplementedException();
        }
    }
}
