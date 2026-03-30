# build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# copy csproj and restore dependencies
COPY IdentityService/IdentityService.csproj IdentityService/
RUN dotnet restore IdentityService/IdentityService.csproj

# copy the rest of the source code
COPY IdentityService IdentityService

# build and publish the application
RUN dotnet build IdentityService/IdentityService.csproj -c Relase -o build
RUN dotnet publish IdentityService/IdentityService.csproj -c Release -o publish

# runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# copy the published application from the build stage
COPY --from=build /src/publish .

# expose the port the application will run on
EXPOSE 8080

# set the entry point to run the application
ENTRYPOINT ["dotnet", "IdentityService.dll"]