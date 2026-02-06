# Usamos la imagen base de .NET 10 para el SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Copiamos los archivos de proyecto y restauramos las dependencias
COPY src/SmartAssistant.sln src/
COPY src/SmartAssistant.API/*.csproj src/SmartAssistant.API/
COPY src/SmartAssistant.Application/*.csproj src/SmartAssistant.Application/
COPY src/SmartAssistant.Domain/*.csproj src/SmartAssistant.Domain/
COPY src/SmartAssistant.Infrastructure/*.csproj src/SmartAssistant.Infrastructure/
RUN dotnet restore src/SmartAssistant.sln

# Copiamos el resto del código y compilamos
COPY . .
RUN dotnet publish src/SmartAssistant.API/SmartAssistant.API.csproj -c Release -o /out

# Imagen final para ejecutar la app
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "SmartAssistant.API.dll"]
