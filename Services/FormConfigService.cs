using eHONO.Models;
using System.Text.Json;

namespace eHONO.Services
{
    public interface IFormConfigService
    {
        //Task<FormConfig?> LoadConfigAsync(string configPath);
        Task<FormConfigWithPresentation?> LoadConfigWithPresentationAsync(string userName, string idForm);
    }

    public class FormConfigService : IFormConfigService
    {
        private readonly AppQueryService _AppQueryService;
        //private readonly HttpClient _httpClient;
        private readonly ILogger<FormConfigService>? _logger;

        public FormConfigService(AppQueryService appQueryService, ILogger<FormConfigService>? logger = null)
        {
            _AppQueryService = appQueryService;
            _logger = logger;
        }

        //public async Task<FormConfig?> LoadConfigAsync(string configPath)
        //{
        //    try
        //    {
        //        var json = await _httpClient.GetStringAsync(configPath);

        //        var options = new JsonSerializerOptions
        //        {
        //            PropertyNameCaseInsensitive = true
        //        };

        //        return JsonSerializer.Deserialize<FormConfig>(json, options);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger?.LogError(ex, "Erreur lors du chargement de la configuration: {ConfigPath}", configPath);
        //        return null;
        //    }
        //}

        public async Task<FormConfigWithPresentation?> LoadConfigWithPresentationAsync(string userName, string idForm)
        {
            try
            {
                var json = await _AppQueryService.GetFormPresentation(userName,idForm,"Default");

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                if (!string.IsNullOrEmpty(json))
                {


                    FormConfigWithPresentation? fcp = JsonSerializer.Deserialize<FormConfigWithPresentation>(json, options);
                    if (fcp != null)
                    {
                        return fcp;
                    }
                }
                return new FormConfigWithPresentation { IdForm = idForm };
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Erreur lors du chargement de la configuration avec présentation: {idForm}", idForm);
                return null;
            }
        }
    }

    // Enregistrement dans Program.cs
    // builder.Services.AddScoped<IFormConfigService, FormConfigService>();
    // builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
}
