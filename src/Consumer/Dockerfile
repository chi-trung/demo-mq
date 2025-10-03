FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/Consumer/Consumer.csproj", "src/Consumer/"]
RUN dotnet restore "src/Consumer/Consumer.csproj"

COPY . .
WORKDIR /src/src/Consumer
# Ensure publish performs restore if needed (avoid --no-restore which can fail when cache/restore state is inconsistent)
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "Consumer.dll"]
