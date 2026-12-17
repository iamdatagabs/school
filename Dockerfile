FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY SchoolOps.Api/SchoolOps.Api.csproj SchoolOps.Api/
RUN dotnet restore SchoolOps.Api/SchoolOps.Api.csproj
COPY . .
RUN dotnet publish SchoolOps.Api/SchoolOps.Api.csproj -c Release -o /app/publish /p:UseAppHost=false
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet","SchoolOps.Api.dll"]