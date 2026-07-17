FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY ["NuGet.Config", "."]
COPY ["Directory.Build.props", "."]
COPY ["src/backend/WeTalk.Domain/WeTalk.Domain.csproj", "src/backend/WeTalk.Domain/"]
COPY ["src/backend/WeTalk.Application/WeTalk.Application.csproj", "src/backend/WeTalk.Application/"]
COPY ["src/backend/WeTalk.Infrastructure/WeTalk.Infrastructure.csproj", "src/backend/WeTalk.Infrastructure/"]
COPY ["src/backend/WeTalk.Api/WeTalk.Api.csproj", "src/backend/WeTalk.Api/"]
RUN dotnet restore "src/backend/WeTalk.Api/WeTalk.Api.csproj"
COPY src/backend src/backend
RUN dotnet publish "src/backend/WeTalk.Api/WeTalk.Api.csproj" -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "WeTalk.Api.dll"]
