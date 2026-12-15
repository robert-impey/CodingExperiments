using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;

namespace Microsoft.ServiceModel.Samples
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.WebHost.UseUrls("http://localhost:8000");
            builder.Services.AddServiceModelServices();
            builder.Services.AddServiceModelMetadata();

            var app = builder.Build();
            app.UseServiceModel(serviceBuilder =>
            {
                serviceBuilder.AddService<Calculator>();
                serviceBuilder.AddServiceEndpoint<Calculator, ICalculator>(
                    new WSHttpBinding(SecurityMode.None),
                    "/ServiceModelSamples/Service/CalculatorService"
                );

                var smb = app.Services.GetRequiredService<ServiceMetadataBehavior>();
                smb.HttpGetEnabled = true;
            });

            await app.StartAsync();
            Console.WriteLine("The service is ready.");
            Console.WriteLine("Press <ENTER> to terminate service.");
            Console.ReadLine();

            await app.StopAsync();
        }
    }
}
