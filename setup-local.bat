@echo off
REM MemeStream Local Development Setup Script for Windows

echo Setting up MemeStream for local development...

REM Check if Docker Compose is installed
docker compose version >nul 2>&1
if %errorlevel% neq 0 (
    echo Docker Desktop with Docker Compose is required. Install and start Docker Desktop first.
    exit /b 1
)

if not exist ".env" (
    copy ".env.example" ".env" >nul
    echo Created .env from .env.example. Replace POSTGRES_PASSWORD and JWT_KEY, then run this script again.
    notepad .env
    exit /b 1
)

findstr /i /c:"REPLACE_WITH" .env >nul
if %errorlevel% equ 0 (
    echo Replace all REPLACE_WITH placeholders in .env before starting.
    notepad .env
    exit /b 1
)

docker compose up --build -d
if %errorlevel% neq 0 (
    echo Docker Compose failed. Check the error output above.
    exit /b 1
)

echo Services started. Check with: docker compose ps
echo Frontend: http://localhost:5173
echo API docs: http://localhost:5216/swagger
echo Logs: docker compose logs -f backend
echo Stop: docker compose down
