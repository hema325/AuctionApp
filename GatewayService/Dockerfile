# build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# copy csproj and restore dependencies
COPY GatewayService/GatewayService.csproj GatewayService/
RUN dotnet restore GatewayService/GatewayService.csproj

# copy the rest of the source code
COPY GatewayService GatewayService

# build and publish the application
RUN dotnet build GatewayService/GatewayService.csproj -c Release -o build
RUN dotnet publish GatewayService/GatewayService.csproj -c Release -o publish

# runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# copy the published application from the build stage
COPY --from=build /src/publish .
COPY ssl ssl

# expose the port the application will run on
EXPOSE 8080

# set the entry point to run the application
ENTRYPOINT ["dotnet", "GatewayService.dll"]