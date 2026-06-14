#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base

ENV LD_LIBRARY_PATH /app/runtimes/linux-x64/native/

USER app
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["samples/Trade.Sample/Trade.Sample.csproj", "samples/Trade.Sample/"]
COPY ["src/Ctp.Sdk.Data/Ctp.Sdk.Data.csproj", "src/Ctp.Sdk.Data/"]
COPY ["src/Ctp.Sdk.Trade/Ctp.Sdk.Trade.csproj", "src/Ctp.Sdk.Trade/"]
COPY ["src/Trade.Client.Abstract/Trade.Client.Abstract.csproj", "src/Trade.Client.Abstract/"]
COPY ["src/Trade.Client.Core/Trade.Client.Core.csproj", "src/Trade.Client.Core/"]
RUN dotnet restore "./samples/Trade.Sample/Trade.Sample.csproj"
COPY . .
WORKDIR "/src/samples/Trade.Sample"
RUN dotnet build "./Trade.Sample.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Trade.Sample.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Trade.Sample.dll"]