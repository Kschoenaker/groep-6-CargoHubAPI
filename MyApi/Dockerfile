FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

#dependencies
COPY MyApi.csproj ./
RUN dotnet restore MyApi.csproj

COPY . .

#publish application
RUN dotnet publish MyApi.csproj \
    -c Release \
    -o /app/publish \
    --no-restore


#de runtime?
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

COPY --from=build /app/publish .

#asp dotnet core configureren
ENV ASPNETCORE_URLS=http://+:3000

EXPOSE 3000

ENTRYPOINT ["dotnet", "MyApi.dll"]