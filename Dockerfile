# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files
COPY AITaskManager.sln .
COPY src/AITaskManager.API/AITaskManager.API.csproj src/AITaskManager.API/
COPY src/AITaskManager.Core/AITaskManager.Core.csproj src/AITaskManager.Core/
COPY src/AITaskManager.Application/AITaskManager.Application.csproj src/AITaskManager.Application/
COPY src/AITaskManager.Infrastructure/AITaskManager.Infrastructure.csproj src/AITaskManager.Infrastructure/
COPY tests/AITaskManager.Tests/AITaskManager.Tests.csproj tests/AITaskManager.Tests/

# Restore dependencies
RUN dotnet restore

# Copy source code
COPY src/ src/

# Build and publish
WORKDIR /src/src/AITaskManager.API
RUN dotnet publish -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Copy published files
COPY --from=build /app/publish .

# Create data directory for SQLite database
RUN mkdir -p /app/data

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ConnectionStrings__DefaultConnection="Data Source=/app/data/tasks.db"

# Expose port
EXPOSE 8080

# Run the application
ENTRYPOINT ["dotnet", "AITaskManager.API.dll"]
