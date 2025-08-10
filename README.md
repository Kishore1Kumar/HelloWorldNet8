# Hello World .NET 8 Web Application

A simple .NET 8 web application perfect for Jenkins CI/CD pipeline demonstrations.

## Features

- ✅ **Simple Hello World endpoint**: `GET /`
- ✅ **Beautiful HTML page**: `GET /page`
- ✅ **JSON API**: `GET /api/hello`
- ✅ **Health check**: `GET /health`
- ✅ **System info**: `GET /info`
- ✅ **Ready for Jenkins pipelines**
- ✅ **Docker & Kubernetes compatible**

## Quick Start

### Run Locally
```bash
dotnet run
```

### Build for Production
```bash
dotnet publish --configuration Release --output ./publish
```

### Self-Contained Build (for containers)
```bash
dotnet publish --configuration Release --self-contained true --runtime linux-x64 --output ./publish
```

## Endpoints

| Endpoint | Description | Response Type |
|----------|-------------|---------------|
| `/` | Simple text greeting | Text |
| `/page` | Beautiful HTML page | HTML |
| `/api/hello` | JSON API with system info | JSON |
| `/health` | Health check endpoint | JSON |
| `/info` | Detailed system information | JSON |

## Jenkins Pipeline Usage

This application is perfect for demonstrating:
- Building .NET applications
- Running automated tests
- Creating deployment artifacts
- Container deployment
- Health monitoring

## Docker Ready

The application can be easily containerized and deployed to any container platform.

## Environment

- **.NET 8.0**
- **Minimal APIs**
- **No external dependencies**
- **Lightweight and fast**
