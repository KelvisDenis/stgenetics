FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["GoodHamburger.Front/GoodHamburger.Front.csproj", "GoodHamburger.Front/"]
RUN dotnet restore "GoodHamburger.Front/GoodHamburger.Front.csproj"

COPY . .
RUN dotnet publish "GoodHamburger.Front/GoodHamburger.Front.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "GoodHamburger.Front.dll"]
