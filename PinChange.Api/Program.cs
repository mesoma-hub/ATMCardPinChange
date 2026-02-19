
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NetCore8583;
using PinChange.Application.Interfaces;
using PinChange.Application.Services;
using PinChange.Iso8583.Builders;
using PinChange.Iso8583.Factory;
using PinChange.Iso8583.Parsers;
using PinChange.Networking.Clients;

namespace PinChange.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var switchSettings = builder.Services
                .Configure<SwitchConnectionSettings>(builder.Configuration.GetSection("SwitchConnection"));

            // Add services to the container.
            builder.Services.AddSingleton(resolver => resolver.GetRequiredService<IOptions<SwitchConnectionSettings>>().Value);
            builder.Services.AddSingleton<IsoTcpClient>();
            builder.Services.AddSingleton<PinChangeMessageBuilder>();
            builder.Services.AddSingleton<MessageFactory<IsoMessage>>(provider => IsoClientFactory.Create());
            builder.Services.AddSingleton<IsoResponseParser>();
            builder.Services.AddScoped<IPinChangeService, PinChangeService>();
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
