FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /build

COPY MiniHttpServer/MiniHttpServer.csproj MiniHttpServer/

COPY MiniHttpServer.Framework/MiniHttpServer.Framework.csproj MiniHttpServer.Framework/

COPY MiniHttpServer.HtmlTemplating/MiniHttpServer.HtmlTemplating.csproj MiniHttpServer.HtmlTemplating/

COPY MiniHttpServer.ORM/MiniHttpServer.ORM.csproj MiniHttpServer.ORM/

RUN dotnet restore MiniHttpServer/MiniHttpServer.csproj

COPY . .

RUN dotnet publish MiniHttpServer/MiniHttpServer.csproj -o /build/publish

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime

WORKDIR /runtime

RUN apt-get update && apt-get install -y libgssapi-krb5-2

COPY --from=build /build/publish .

ENTRYPOINT ["dotnet", "MiniHttpServer.dll"]