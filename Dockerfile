FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# copy source and restore
COPY . ./
WORKDIR /src/src/forums-service.Api
RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
ENV ASPNETCORE_URLS=http://+:80
ENTRYPOINT ["dotnet", "forums_service.Api.dll"]
