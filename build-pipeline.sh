#!/bin/bash

# Simple Jenkins Pipeline Script for Hello World .NET 8
# Run this in your Jenkins pipeline

set -e

echo "🚀 Starting .NET 8 Hello World Build Pipeline..."

# Build the application
echo "🔨 Building application..."
dotnet build HelloWorldNet8.csproj --configuration Release

# Run tests (if any)
echo "🧪 Running tests..."
# dotnet test (uncomment when you add tests)

# Create deployment artifacts
echo "📦 Creating deployment artifacts..."
mkdir -p artifacts
dotnet publish HelloWorldNet8.csproj \
    --configuration Release \
    --output ./artifacts/publish \
    --self-contained true \
    --runtime linux-x64

# Verify artifacts
echo "✅ Verifying artifacts..."
ls -la ./artifacts/publish

echo "🎊 Build pipeline completed successfully!"
echo "📁 Artifacts ready in: ./artifacts/publish"
