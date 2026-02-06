# =============================================================================
# DOCKERFILE - La Receta para Empaquetar tu Aplicación
# =============================================================================

# PASO 1: Imagen de Compilación (El "Chef")
# Usamos el SDK (Software Development Kit) para compilar el código.
# 'AS build' le pone un nombre a esta etapa para usarla después.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Copiamos los archivos de los proyectos (.csproj) primero.
# Hacemos esto para que Docker pueda "cachear" las librerías y no descargarlas cada vez.
COPY ["src/TaskManager.API/TaskManager.API.csproj", "src/TaskManager.API/"]
COPY ["src/TaskManager.Application/TaskManager.Application.csproj", "src/TaskManager.Application/"]
COPY ["src/TaskManager.Domain/TaskManager.Domain.csproj", "src/TaskManager.Domain/"]
COPY ["src/TaskManager.Infrastructure/TaskManager.Infrastructure.csproj", "src/TaskManager.Infrastructure/"]

# Ejecutamos 'restore' para descargar todas las librerías de NuGet (el internet de C#).
RUN dotnet restore "src/TaskManager.API/TaskManager.API.csproj"

# Ahora copiamos TODO el código fuente de las carpetas.
COPY . .

# Compilamos la aplicación en modo 'Release' (optimizado para velocidad).
# El resultado se guarda en la carpeta /app/publish
RUN dotnet publish "src/TaskManager.API/TaskManager.API.csproj" -c Release -o /app/publish

# -----------------------------------------------------------------------------

# PASO 2: Imagen de Ejecución (El "Plato Final")
# Ahora que ya compilamos, ya no necesitamos el SDK (que es pesado).
# Usamos el 'aspnet' runtime, que es mucho más pequeño y rápido.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Copiamos solo los archivos compilados que generamos en el PASO 1.
# Esto hace que nuestra imagen final sea muy ligera.
COPY --from=build /app/publish .

# Exponemos el puerto 8080 para que el mundo pueda entrar a nuestra API.
EXPOSE 8080

# El comando final que arranca la aplicación cuando el contenedor se enciende.
ENTRYPOINT ["dotnet", "TaskManager.API.dll"]
