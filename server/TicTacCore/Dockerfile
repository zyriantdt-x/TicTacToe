# Stage 1: Build the .NET application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

# Set the working directory
WORKDIR /src

# Copy the project file and restore dependencies
COPY ./*.csproj ./
RUN dotnet restore

# Copy the rest of the application code
COPY ./ ./

# Build the application
RUN dotnet publish -c Release -o /app/publish

# Stage 2: Create the runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

# Set the working directory
WORKDIR /app

# Copy the published application from the build stage
COPY --from=build /app/publish .

# Start the application
ENTRYPOINT ["dotnet", "TicTacCore.dll"]