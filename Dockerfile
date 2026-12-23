FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["DonationHub.API/DonationHub.API.csproj", "DonationHub.API/"]
COPY ["DonationHub.Application/DonationHub.Application.csproj", "DonationHub.Application/"]
COPY ["DonationHub.Domain/DonationHub.Domain.csproj", "DonationHub.Domain/"]
COPY ["DonationHub.Infrastructure/DonationHub.Infrastructure.csproj", "DonationHub.Infrastructure/"]
COPY ["DonationHub.Shared/DonationHub.Shared.csproj", "DonationHub.Shared/"]

RUN dotnet restore "DonationHub.API/DonationHub.API.csproj"

COPY . .
RUN dotnet publish "DonationHub.API/DonationHub.API.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
COPY --from=build /src/DonationHub.API/appsettings-example.json ./appsettings.json

RUN mkdir -p /app/uploads && chown app:app /app/uploads
VOLUME ["/app/uploads"]

USER app
ENTRYPOINT ["dotnet", "DonationHub.API.dll"]
