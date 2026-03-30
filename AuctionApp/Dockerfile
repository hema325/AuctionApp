
# build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# copy csproj and restore dependencies
COPY AuctionApp/AuctionService.csproj AuctionService/
COPY Contracts/Contracts.csproj Contracts/
RUN dotnet restore ./AuctionService/AuctionService.csproj

# copy the rest of the source code
COPY AuctionApp AuctionService
COPY Contracts Contracts


# build and publish the application
RUN dotnet build AuctionService/AuctionService.csproj -c Release -o build
RUN dotnet publish AuctionService/AuctionService.csproj -c Release -o publish

# runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# copy the published application from the build stage
COPY --from=build /src/publish .

# expose the port the application will run on
EXPOSE 8080

# set the entry point to run the application
ENTRYPOINT ["dotnet", "AuctionService.dll"]






