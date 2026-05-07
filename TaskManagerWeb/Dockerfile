# СТАДИЯ 1: Сборка
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Копируем проект и скачиваем пакеты
COPY ["TaskManagerWeb.csproj", "."]
RUN dotnet restore "TaskManagerWeb.csproj"

# Копируем весь код и собираем
COPY . .
RUN dotnet build "TaskManagerWeb.csproj" -c Release -o /app/build

# Публикуем
RUN dotnet publish "TaskManagerWeb.csproj" -c Release -o /app/publish

# СТАДИЯ 2: Запуск
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 80
ENTRYPOINT ["dotnet", "TaskManagerWeb.dll"]