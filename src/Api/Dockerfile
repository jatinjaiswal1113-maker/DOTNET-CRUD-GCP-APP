# Stage 1: Build the application
# We use the .NET 5 SDK image which contains all the tools to build the app.
FROM mcr.microsoft.com/dotnet/sdk:5.0 AS build
WORKDIR /app

COPY Api/dotnet_crud_gcp_app.Api.csproj ./ 
RUN dotnet restore

COPY Api/. ./ 
COPY Data ./Data
COPY Shared ./Shared

RUN dotnet publish -c Release -o out

# Stage 2: Create the final, smaller runtime image
# We use the ASP.NET runtime image, which is much smaller than the SDK image.
FROM mcr.microsoft.com/dotnet/aspnet:5.0
WORKDIR /app
COPY --from=build /app/out .
ENTRYPOINT ["dotnet", "dotnet_crud_gcp_app.Api.dll"]

