using Core.Domain.Contract;
using Core.Domain.Setting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace RabbitMqService;

public static class Startup
{
    public static void AddRabbitMq(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IMessageQueueService, RabbitMqService>();
        
        var rabbitMqConfig = configuration.GetSection(nameof(RabbitMqConfig)).Get<RabbitMqConfig>();
        if (rabbitMqConfig is not null)
            services.AddSingleton(rabbitMqConfig);
    }
}