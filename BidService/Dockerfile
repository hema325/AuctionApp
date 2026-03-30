# build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# copy csproj and restore dependencies
COPY Contracts/Contracts.csproj Contracts/
COPY BidService/BidService.csproj BidService/
RUN dotnet restore BidService/BidService.csproj

# copy the rest of the code
COPY Contracts Contracts
COPY BidService BidService

# build and publish the application
RUN dotnet build BidService/BidService.csproj -c Release -o build
RUN dotnet publish BidService/BidService.csproj -c Release -o publish

# runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

#copy the published application from the build stage
COPY --from=build /src/publish .

# set the entry point to run the application
ENTRYPOINT ["dotnet", "BidService.dll"]
