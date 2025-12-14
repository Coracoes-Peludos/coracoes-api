## ----------------------------------------------------------------------
## ETAPA 1: BASE (Runtime)
## Usamos a imagem ASP.NET, que é otimizada para execução.
## ----------------------------------------------------------------------
#FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
#WORKDIR /app
#
## Render usa a porta 10000 por padrão.
## A variável ASPNETCORE_URLS garante que o Kestrel escute nessa porta.
#ENV ASPNETCORE_URLS=http://+:10000
#EXPOSE 10000
#
## ----------------------------------------------------------------------
## ETAPA 2: BUILD
## Usamos a imagem SDK completa para compilar o código.
## ----------------------------------------------------------------------
#FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
#ARG BUILD_CONFIGURATION=Release
#WORKDIR /src
#
## Copiar csproj e restaurar as dependências
## Isso aproveita o cache do Docker se as dependências não mudarem.
#COPY ["CoracoesPeludos.csproj", "./"]
#RUN dotnet restore "CoracoesPeludos.csproj"
#
## Copiar todo o código restante
#COPY . .
## Construir o projeto
#RUN dotnet build "CoracoesPeludos.csproj" -c $BUILD_CONFIGURATION -o /app/build
#
## ----------------------------------------------------------------------
## ETAPA 3: PUBLISH
## Publicar o código compilado e remover arquivos desnecessários.
## ----------------------------------------------------------------------
#FROM build AS publish
#ARG BUILD_CONFIGURATION=Release
## Publicar para o diretório /app/publish
## O argumento /p:UseAppHost=false é necessário para contêineres Linux mais antigos.
#RUN dotnet publish "CoracoesPeludos.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false
#
## ----------------------------------------------------------------------
## ETAPA 4: FINAL (Cria a imagem final leve)
## Copia apenas o runtime e o código publicado da Etapa 3.
## ----------------------------------------------------------------------
#FROM base AS final
#WORKDIR /app
#COPY --from=publish /app/publish .
#
## Define o ponto de entrada para iniciar a API
#ENTRYPOINT ["dotnet", "CoracoesPeludos.dll"]
# ----------------------------------------------------------------------
# ETAPA 1: BASE (Runtime)
# ----------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app

# --- AJUSTE PARA RAILWAY ---
# O .NET 8 já roda na porta 8080 por padrão, mas é bom ser explícito.
# Removemos o 10000 do Render.
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

# ----------------------------------------------------------------------
# ETAPA 2: BUILD
# ----------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# ATENÇÃO AQUI:
# Se o seu Dockerfile está na raiz (ao lado da pasta .git),
# mas o .csproj está dentro de uma pasta, o COPY abaixo deve ser ajustado.
# Se o Dockerfile está ao lado do .csproj, mantenha assim:
COPY ["CoracoesPeludos.csproj", "./"]
RUN dotnet restore "CoracoesPeludos.csproj"

COPY . .
RUN dotnet build "CoracoesPeludos.csproj" -c $BUILD_CONFIGURATION -o /app/build

# ----------------------------------------------------------------------
# ETAPA 3: PUBLISH
# ----------------------------------------------------------------------
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "CoracoesPeludos.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# ----------------------------------------------------------------------
# ETAPA 4: FINAL
# ----------------------------------------------------------------------
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "CoracoesPeludos.dll"]
