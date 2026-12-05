#!/bin/bash

# MemeStream Local Development Setup Script

echo "🚀 Setting up MemeStream for local development..."

# Check if Docker Compose is installed
if ! command -v docker &> /dev/null; then
    echo "Docker Desktop is required. Install and start Docker Desktop first."
    exit 1
fi

if ! docker compose version &> /dev/null; then
    echo "Docker Compose is unavailable. Update Docker Desktop."
    exit 1
fi

if [ ! -f ".env" ]; then
    cp .env.example .env
    echo "Created .env from .env.example. Set POSTGRES_PASSWORD and JWT_KEY, then run this script again."
    exit 1
fi

if grep -qi "REPLACE_WITH" .env; then
    echo "Replace all REPLACE_WITH placeholders in .env before starting."
    exit 1
fi

docker compose up --build -d || exit 1

echo "Services started. Check with: docker compose ps"
echo "Frontend: http://localhost:5173"
echo "API docs: http://localhost:5216/swagger"
echo "Logs: docker compose logs -f backend"
echo "Stop: docker compose down"
