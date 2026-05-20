FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY . .

ENTRYPOINT ["dotnet", "order_service.dll"]
