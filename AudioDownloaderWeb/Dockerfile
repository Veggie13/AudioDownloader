# ---------- Build ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project file first for layer caching
COPY *.csproj ./
RUN dotnet restore

# Copy the remaining source
COPY . .

# Publish
RUN dotnet publish -c Release -o /app/publish --no-restore

# ---------- Runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0

RUN apt-get update \
    && apt-get install -y --no-install-recommends \
        ffmpeg \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app

COPY --from=build /app/publish .

RUN mkdir -p /var/dpkeys

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_DATA_PROTECTION__KEYS__PATH=/var/dpkeys
ENV TMPDIR=/tmp

EXPOSE 8080

ENTRYPOINT ["dotnet", "AudioDownloaderWeb.dll"]
