# Deploy MemeStream to Render

This guide deploys the API and frontend from this repository. Before deploying, create a managed PostgreSQL database that accepts connections from Render. Check the current pricing, backups, and connection limits for your chosen provider.

## 1. Prepare credentials

Create a separate production database and a private JWT signing key of at least 32 random characters. Keep credentials in Render's environment-variable dashboard or a password manager. Never commit production credentials, `.env` files, or real values in documentation.

The database setting must use Npgsql's connection-string format:

```text
Host=<host>;Port=5432;Database=<database>;Username=<username>;Password=<password>;SSL Mode=Require
```

## 2. Deploy the API

Create a Render Web Service connected to this repository:

- Root Directory: `MemeStreamApi`
- Runtime: Docker
- Dockerfile Path: `./Dockerfile`
- Health Check Path: `/health`

Set these environment variables in Render:

| Key | Value |
| --- | --- |
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__MemeStreamDb` | Your production Npgsql connection string |
| `Jwt__Key` | Your private random signing key (at least 32 characters) |
| `Jwt__Issuer` | Your API's public HTTPS URL |
| `Jwt__Audience` | Your frontend's public HTTPS URL |
| `FRONTEND_URL` | Your frontend's public HTTPS URL |
| `GEMINI_API_KEY` | Optional; required for Gemini-powered detection |
| `MODEL_NAME` | `gemini-1.5-flash` |
| `SENDER_NAME` | Optional; required for email features |
| `SENDER_EMAIL` | Optional; required for email features |
| `SMTP_SERVER` | Optional; required for email features |
| `SMTP_PORT` | Optional; typically `587` |
| `SMTP_USERNAME` | Optional; required for email features |
| `SMTP_PASSWORD` | Optional; required for email features |

Use your own values for optional integrations, or leave them unset until you are ready to test those features.

## 3. Deploy the frontend

Create a Render Static Site:

- Root Directory: `frontend`
- Build Command: `npm ci && npm run build`
- Publish Directory: `dist`

Set this build environment variable to the API's public HTTPS URL:

```text
VITE_API_BASE_URL=https://<your-api-host>/api
```

The frontend URL is compiled into the static build, so redeploy after changing it.

## 4. Verify the deployment

1. Check the API logs for successful database migrations. The API stops starting if a migration fails.
2. Visit `https://<your-api-host>/health`.
3. Visit the frontend and test registration, login, and a basic post.
4. Configure and test Gemini and email features separately.

## Security and operations

- Never put secrets in tracked files, GitHub Actions logs, frontend variables, or screenshots.
- Rotate any credential that has ever been committed if it was real.
- Use a separate production database and enable provider backups.
- Restrict CORS to the exact deployed frontend URL using `FRONTEND_URL`.
- Uploaded files may require durable external storage; verify the app's upload configuration before relying on local container storage.
