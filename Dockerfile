# 1. aşama: SDK imajı ile derle.
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Önce yalnızca proje dosyaları: paketler değişmedikçe bu katman önbellekten gelir.
COPY src/JobTrack.Domain/JobTrack.Domain.csproj src/JobTrack.Domain/
COPY src/JobTrack.Application/JobTrack.Application.csproj src/JobTrack.Application/
COPY src/JobTrack.Infrastructure/JobTrack.Infrastructure.csproj src/JobTrack.Infrastructure/
COPY src/JobTrack.Api/JobTrack.Api.csproj src/JobTrack.Api/
RUN dotnet restore src/JobTrack.Api/JobTrack.Api.csproj

COPY src/ src/
RUN dotnet publish src/JobTrack.Api/JobTrack.Api.csproj -c Release -o /app --no-restore

# 2. aşama: yalnızca çalışma ortamı. SDK ve kaynak kod son imaja girmez.
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .
# Root olmayan kullanıcı ile çalıştır.
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "JobTrack.Api.dll"]