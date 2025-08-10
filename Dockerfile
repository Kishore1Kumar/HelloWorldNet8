# Dockerfile for Hello World .NET 8
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["HelloWorldNet8.csproj", "."]
RUN dotnet restore "HelloWorldNet8.csproj"
COPY . .
WORKDIR "/src"
RUN dotnet build "HelloWorldNet8.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "HelloWorldNet8.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HelloWorldNet8.dll"]
