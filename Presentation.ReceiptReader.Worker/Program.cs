using Core.Application.Service;
using Core.Application.Service.ReceiptReaderHelper.BankReceiptReaderHelper;
using Core.Application.Service.ReceiptReaderHelper.BankReceiptReaderHelper.Base;
using Core.Domain.Contract;
using Core.Domain.EnumType;
using Core.Domain.Setting;
using Infrastructure.IranOcr;
using Presentation.ReceiptReader.Worker;
using RabbitMqService;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Services.AddIranOcr(builder.Configuration);
builder.Services.AddRabbitMq(builder.Configuration);

var host = builder.Build();
host.Run();