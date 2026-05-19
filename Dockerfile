FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY APalavraEssential.csproj ./
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000
ENV Admin__Senha="sua-senha-super-segura"

EXPOSE 10000
ENTRYPOINT ["dotnet", "APalavraEssential.dll"]
