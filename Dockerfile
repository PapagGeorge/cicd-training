# Multi-stage build: compile and publish with the SDK image,
# then run the output on the smaller ASP.NET runtime image.

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY MyApi.sln ./
COPY src/MyApi/MyApi.csproj src/MyApi/
COPY tests/MyApi.Tests/MyApi.Tests.csproj tests/MyApi.Tests/
RUN dotnet restore src/MyApi/MyApi.csproj
COPY src/ src/
RUN dotnet publish src/MyApi/MyApi.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "MyApi.dll"]
