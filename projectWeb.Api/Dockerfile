# Etapa 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Establecer directorio de trabajo
WORKDIR /src

# Copiar archivos csproj y restaurar dependencias
COPY projectWeb.Api/*.csproj ./projectWeb.Api/
COPY projectWeb.Application/*.csproj ./projectWeb.Application/
COPY projectWeb.Domain/*.csproj ./projectWeb.Domain/
COPY projectWeb.Infrastructure/*.csproj ./projectWeb.Infrastructure/

# Restaurar paquetes NuGet
RUN dotnet restore projectWeb.Api/projectWeb.Api.csproj

# Copiar todo el código fuente
COPY . .

# Publicar proyecto en modo Release
RUN dotnet publish projectWeb.Api/projectWeb.Api.csproj -c Release -o /app 

# Etapa 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

# Establecer directorio de trabajo
WORKDIR /app

# Copiar los archivos publicados desde la etapa de build
COPY --from=build /app ./

# Exponer puerto de la API
EXPOSE 5106

# Configurar variable de entorno (opcional)
ENV DOTNET_RUNNING_IN_CONTAINER=true
ENV DOTNET_USE_POLLING_FILE_WATCHER=1

# Comando para ejecutar la API
ENTRYPOINT ["dotnet", "projectWeb.Api.dll"]


# ejecutar :  docker run -d -p 5106:5106 projectweb-api:latest
