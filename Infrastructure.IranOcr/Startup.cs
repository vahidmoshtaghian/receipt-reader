using Core.Application.Service;
using Core.Application.Service.ReceiptReaderHelper.BankReceiptReaderHelper;
using Core.Application.Service.ReceiptReaderHelper.BankReceiptReaderHelper.Base;
using Core.Domain.Contract;
using Core.Domain.EnumType;
using Core.Domain.Setting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.IranOcr;

public static class Startup
{
    public static void AddIranOcr(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IReceiptReaderService, ReceiptReaderServiceService>();
        services.AddScoped<IOcrService, IranOcrService>();

        var iranOcrConfig = configuration.GetSection(nameof(IranOcrConfig)).Get<IranOcrConfig>();
        if (iranOcrConfig is not null)
            services.AddSingleton(iranOcrConfig);

        services.AddKeyedScoped<IReceiptReaderHelper, MellatReceiptReaderHelper>(BankType.Mellat);
    }
}