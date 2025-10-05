FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Presentation.Consumer.Api/Presentation.Consumer.Api.csproj", "Presentation.Consumer.Api/"]
COPY ["Infrastructure.RabbitMq/Infrastructure.RabbitMq.csproj", "Infrastructure.RabbitMq/"]
COPY ["Core.Application/Core.Application.csproj", "Core.Application/"]
COPY ["Core.Domain/Core.Domain.csproj", "Core.Domain/"]
RUN dotnet restore "Presentation.Consumer.Api/Presentation.Consumer.Api.csproj"
COPY . .
WORKDIR "/src/Presentation.Consumer.Api"
RUN dotnet build "Presentation.Consumer.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Presentation.Consumer.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Presentation.Consumer.Api.dll"]
