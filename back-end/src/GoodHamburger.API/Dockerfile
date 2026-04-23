FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/GoodHamburger.API/GoodHamburger.API.csproj", "src/GoodHamburger.API/"]
COPY ["src/GoodHamburger.Application/GoodHamburger.Application.csproj", "src/GoodHamburger.Application/"]
COPY ["src/GoodHamburger.Domain/GoodHamburger.Domain.csproj", "src/GoodHamburger.Domain/"]
COPY ["src/GoodHamburger.Infra/GoodHamburger.Infra.csproj", "src/GoodHamburger.Infra/"]

RUN dotnet restore "src/GoodHamburger.API/GoodHamburger.API.csproj"

COPY . .
RUN dotnet publish "src/GoodHamburger.API/GoodHamburger.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "GoodHamburger.API.dll"]
