using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpinionesClientesETL.Data.Interfaces;
using OpinionesClientesETL.Data.Services;

namespace OpinionesClientesETL.Load
{
    /// <summary>
    /// Crea el Host y registra los servicios (inyección de dependencias),
    /// igual que el AppHost del proyecto del profesor.
    /// </summary>
    public static class AppHost
    {
        public static IHost CreateHost(string[] args)
        {
            return Host.CreateDefaultBuilder(args)
                .ConfigureServices((context, services) =>
                {
                    services.AddTransient<IFuenteService, FuenteService>();
                    services.AddTransient<IClientService, ClientService>();
                    services.AddTransient<IProductService, ProductService>();
                    services.AddTransient<ISurveyService, SurveyService>();
                    services.AddTransient<ISocialCommentService, SocialCommentService>();
                    services.AddTransient<IWebReviewService, WebReviewService>();
                })
                .Build();
        }
    }
}
