FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY backend/src ./backend/src
RUN dotnet restore backend/src/Trinetra.Api/Trinetra.Api.csproj
RUN dotnet publish backend/src/Trinetra.Api/Trinetra.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "Trinetra.Api.dll"]

