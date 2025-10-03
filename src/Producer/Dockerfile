FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore
COPY ["src/Producer/Producer.csproj", "src/Producer/"]
RUN dotnet restore "src/Producer/Producer.csproj"

# Copy everything and publish
COPY . .
WORKDIR /src/src/Producer
# Ensure publish performs restore if needed (avoid --no-restore which can fail when cache/restore state is inconsistent)
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "Producer.dll"]
