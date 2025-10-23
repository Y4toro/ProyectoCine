# Usa la imagen SDK para construir la aplicación
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Copia los archivos del proyecto y restaura las dependencias
WORKDIR /src
COPY ["Proyecto.csproj", "./"]
RUN dotnet restore "Proyecto.csproj"

# Copia todo el código
COPY . .

# Publica la aplicación
RUN dotnet publish "Proyecto.csproj" -c Release -o /app/publish

# Usa la imagen runtime para ejecutar la aplicación
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Inicia la aplicación (debe coincidir con el nombre de tu DLL)
ENTRYPOINT ["dotnet", "Proyecto.dll"]
