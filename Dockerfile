FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

COPY ["global.json", "./"]
COPY ["Redarbor.sln", "./"]
COPY ["src/Redarbor.Domain/Redarbor.Domain.csproj", "src/Redarbor.Domain/"]
COPY ["src/Redarbor.Application/Redarbor.Application.csproj", "src/Redarbor.Application/"]
COPY ["src/Redarbor.Infrastructure/Redarbor.Infrastructure.csproj", "src/Redarbor.Infrastructure/"]
COPY ["src/Redarbor.Api/Redarbor.Api.csproj", "src/Redarbor.Api/"]

RUN dotnet restore "src/Redarbor.Api/Redarbor.Api.csproj"

COPY . .

RUN dotnet publish "src/Redarbor.Api/Redarbor.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS final
WORKDIR /app
EXPOSE 80
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Redarbor.Api.dll"]
