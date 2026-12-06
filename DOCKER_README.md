# MemeStream Docker Setup

Docker Compose runs the API, frontend, and a local PostgreSQL database. Docker Desktop is required; the database port is bound to this computer only.

## Windows quick start

1. Install and start Docker Desktop.
2. From the repository root, copy the template and edit the local-only values:

   ```powershell
   Copy-Item .env.example .env
   notepad .env
   ```

   Replace `POSTGRES_PASSWORD` and `JWT_KEY` with private local values. `JWT_KEY` must be at least 32 characters. Leave Gemini and Brevo settings empty unless you want to test those integrations.
3. Start the services:

   ```powershell
   docker compose up --build
   ```

4. Open:
   - Frontend: http://localhost:5173
   - API: http://localhost:5216
   - Swagger: http://localhost:5216/swagger

The API waits for PostgreSQL and applies database migrations at startup. If startup fails, check the terminal output.

## Useful commands

```powershell
docker compose ps
docker compose logs -f backend
docker compose down
```

`docker compose down` preserves the database volume. To permanently delete the local database and its data, use `docker compose down --volumes`.

## Run the API and frontend without Docker

Install the .NET 10 SDK, Node.js, and PostgreSQL (or create a separate hosted development database). Copy `MemeStreamApi/.env.example` to `MemeStreamApi/.env`, fill in the connection string and JWT values, then run `dotnet run` from the `MemeStreamApi` directory. In another terminal, run `npm ci` and `npm run dev` from `frontend`.

Never commit `.env` files or use development credentials for a production deployment.
