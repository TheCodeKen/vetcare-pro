FROM mcr.microsoft.com/dotnet/sdk:8.0-bookworm-slim AS restore
WORKDIR /src
COPY VetCarePro.csproj ./
RUN dotnet restore VetCarePro.csproj

FROM restore AS build
COPY . .
RUN dotnet build VetCarePro.csproj -c Release --no-restore

FROM build AS publish
RUN dotnet publish VetCarePro.csproj -c Release --no-build --no-restore \
    -p:UseAppHost=false -o /out

FROM mcr.microsoft.com/dotnet/aspnet:8.0-bookworm-slim AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
RUN install -d -m 0700 -o app -g app /home/app/.aspnet/DataProtection-Keys
COPY --from=publish /out/ ./
USER $APP_UID
EXPOSE 8080
HEALTHCHECK --interval=15s --timeout=4s --start-period=10s --retries=4 \
    CMD ["bash", "-ec", "exec 3<>/dev/tcp/127.0.0.1/8080; printf 'GET /healthz HTTP/1.1\r\nHost: localhost\r\nConnection: close\r\n\r\n' >&3; read -r protocolo estado resto <&3; test \"$estado\" = 200"]
ENTRYPOINT ["dotnet", "VetCarePro.dll"]
