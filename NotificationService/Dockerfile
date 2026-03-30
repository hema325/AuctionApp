# build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# copy csproj and restore dependencies
COPY Contracts/Contracts.csproj Contracts/
COPY NotificationService/NotificationService.csproj NotificationService/
RUN dotnet restore NotificationService/NotificationService.csproj

# copy the rest of the source code
COPY Contracts Contracts
COPY NotificationService NotificationService

# build and publish the application
RUN dotnet build NotificationService/NotificationService.csproj -c Release -o build
RUN dotnet publish NotificationService/NotificationService.csproj -c Release -o publish

# runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKdIR /app

# copy the published output from the build stage
COPY --from=build /src/publish .

# set the entry point for the application
Entrypoint ["dotnet", "NotificationService.dll"]