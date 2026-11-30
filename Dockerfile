# Multi-stage build para ASP.NET Core 9.0 en Render
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar csproj y restaurar dependencias
COPY ["CalendarioCande.csproj", "./"]
RUN dotnet restore "CalendarioCande.csproj"

# Copiar el resto del código y publicar en Release
COPY . .
RUN dotnet publish "CalendarioCande.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage con ASP.NET Core 9.0
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Copiar base de datos inicial si está presente
COPY [c]alendario.db* ./

# Configurar variables de entorno y exponer el puerto 10000 para Render
ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

ENTRYPOINT ["dotnet", "CalendarioCande.dll"]
