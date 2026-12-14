# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["BookStore.Service/BookStore.Service.csproj", "BookStore.Service/"]
COPY ["BookStore.BL/BookStore.BL.csproj", "BookStore.BL/"]
COPY ["BookStore.DataAccess/BookStore.DataAccess.csproj", "BookStore.DataAccess/"]

RUN dotnet restore "BookStore.Service/BookStore.Service.csproj"

COPY . .
WORKDIR "/src/BookStore.Service"
RUN dotnet publish "BookStore.Service.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Development 

ENTRYPOINT ["dotnet", "BookStore.Service.dll"]