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

        public async Task SendPasswordResetLinkAsync(ApplicationUser user, string email, string resetLink)
        {
            ApsEmailTemplate? template = await _AppQueryService.GetEmailTemplateAsync("Fournisseur_ResetPassword", "FR");
            string subject = template == null ? "Réinitialisation de votre mot de passe" : template.Subject;
            string htmlMessage = template == null ? $"""
                <p>Bonjour {user.UserName},</p>
                <p>Vous avez demandé la réinitialisation de votre mot de passe.</p>
                <p><a href='{resetLink}'>Cliquez ici pour réinitialiser votre mot de passe</a></p>
                <p>Si vous n'êtes pas à l'origine de cette demande, ignorez cet e-mail.</p>
                """ : template.Body.Replace("$UserDisplayName$", user.DisplayName).Replace("$resetLink$", resetLink);
            await _AppQueryService.SendEmailAsync(email, subject, htmlMessage);
        }
    }
}
