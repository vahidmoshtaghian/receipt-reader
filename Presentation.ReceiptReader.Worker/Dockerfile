FROM mcr.microsoft.com/dotnet/runtime:9.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Presentation.ReceiptReader.Worker/Presentation.ReceiptReader.Worker.csproj", "Presentation.ReceiptReader.Worker/"]
COPY ["Infrastructure.IranOcr/Infrastructure.IranOcr.csproj", "Infrastructure.IranOcr/"]
COPY ["Core.Application/Core.Application.csproj", "Core.Application/"]
COPY ["Core.Domain/Core.Domain.csproj", "Core.Domain/"]
COPY ["Infrastructure.RabbitMq/Infrastructure.RabbitMq.csproj", "Infrastructure.RabbitMq/"]
RUN dotnet restore "Presentation.ReceiptReader.Worker/Presentation.ReceiptReader.Worker.csproj"
COPY . .
WORKDIR "/src/Presentation.ReceiptReader.Worker"
RUN dotnet build "Presentation.ReceiptReader.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Presentation.ReceiptReader.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Presentation.ReceiptReader.Worker.dll"]
