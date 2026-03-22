FROM mcr.microsoft.com/dotnet/sdk:10.0 AS base
WORKDIR /src
COPY RestCountries.Api.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /out
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=base /out .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "RestCountries.Api.dll"]