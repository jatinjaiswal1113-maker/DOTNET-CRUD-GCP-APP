# Stage 1: Build the application
# We use the .NET 5 SDK image which contains all the tools to build the app.
FROM mcr.microsoft.com/dotnet/sdk:5.0 AS build
WORKDIR /app

# Copy the project file and restore dependencies first.
# This leverages Docker's layer caching.
COPY *.csproj ./
RUN dotnet restore

# Copy the rest of the application files and publish the release.
COPY . ./
RUN dotnet publish -c Release -o out

# Stage 2: Create the final, smaller runtime image
# We use the ASP.NET runtime image for a smaller final image size.
FROM mcr.microsoft.com/dotnet/aspnet:5.0 AS runtime
WORKDIR /app
COPY --from=build /app/out ./

# Define the entry point for the container.
ENTRYPOINT ["dotnet", "WebUI.dll"]
