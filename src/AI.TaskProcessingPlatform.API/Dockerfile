FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY . .
RUN dotnet restore "src/AI.TaskProcessingPlatform.API/AI.TaskProcessingPlatform.API.csproj"
RUN dotnet publish "src/AI.TaskProcessingPlatform.API/AI.TaskProcessingPlatform.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AI.TaskProcessingPlatform.API.dll"]
