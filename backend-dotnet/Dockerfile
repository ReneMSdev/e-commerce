# Multi-stage build: SDK image to build, small ASP.NET runtime image to run.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Directory.Build.props .editorconfig QuickCart.slnx ./
COPY src/QuickCart.Api/QuickCart.Api.csproj src/QuickCart.Api/
RUN dotnet restore src/QuickCart.Api/QuickCart.Api.csproj
COPY src/ src/
RUN dotnet publish src/QuickCart.Api/QuickCart.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# The base image's built-in non-root user.
USER $APP_UID
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "QuickCart.Api.dll"]
