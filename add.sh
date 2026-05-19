#!/bin/bash
# Gera arquivos de deploy para APalavraEssential
# Dockerfile, render.yaml, fly.toml, web.config (MonsterASP), railway.json

echo "=== Gerando Dockerfile ==="
cat > Dockerfile << 'EOF'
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
EOF

echo "=== Gerando render.yaml ==="
cat > render.yaml << 'EOF'
services:
  - type: web
    name: apalavra-essential
    env: docker
    plan: free
    dockerfilePath: ./Dockerfile
    envVars:
      - key: ASPNETCORE_ENVIRONMENT
        value: Production
      - key: DatabaseProvider
        value: SQLite
      - key: PORT
        value: "10000"
      - key: Admin__Senha
        value: "sua-senha-super-segura"
EOF

echo "=== Gerando fly.toml ==="
cat > fly.toml << 'EOF'
app = "apalavra-essential"

[build]
  dockerfile = "Dockerfile"

[env]
  ASPNETCORE_ENVIRONMENT = "Production"
  DatabaseProvider = "SQLite"
  PORT = "10000"

[[services]]
  internal_port = 10000
  protocol = "tcp"

  [[services.ports]]
    handlers = ["http"]
    port = 80

  [[services.ports]]
    handlers = ["tls", "http"]
    port = 443

[mounts]
  source = "apalavra_essential_data"
  destination = "/app"
EOF

echo "=== Gerando web.config (MonsterASP) ==="
cat > web.config << 'EOF'
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <location path="." inheritInChildApplications="false">
    <system.webServer>
      <handlers>
        <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
      </handlers>
      <aspNetCore processPath=".\APalavraEssential.exe" stdoutLogEnabled="true" stdoutLogFile=".\logs\stdout" hostingModel="outofprocess">
        <environmentVariables>
          <environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Production" />
          <environmentVariable name="DatabaseProvider" value="SQLite" />
          <environmentVariable name="PORT" value="10000" />
          <environmentVariable name="Admin__Senha" value="sua-senha-super-segura" />
        </environmentVariables>
      </aspNetCore>
    </system.webServer>
  </location>
</configuration>
EOF

echo "=== Gerando railway.json ==="
cat > railway.json << 'EOF'
{
  "build": {
    "builder": "DOCKERFILE",
    "dockerfilePath": "Dockerfile"
  },
  "deploy": {
    "startCommand": "dotnet APalavraEssential.dll",
    "restartPolicyType": "ON_FAILURE"
  }
}
EOF

echo ""
echo "✅ Arquivos gerados com sucesso!"
echo "   - Dockerfile"
echo "   - render.yaml"
echo "   - fly.toml"
echo "   - web.config (MonsterASP)"
echo "   - railway.json"
echo ""
echo "⚠️ Substitua 'sua-senha-super-segura' pela senha real do admin."
echo "   No Render e MonsterASP, a senha está no arquivo;"
echo "   No Fly.io, configure via: fly secrets set Admin__Senha=sua-senha"
