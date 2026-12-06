# MemeStream Frontend

The frontend is a React 19 application built with Vite. It communicates with the ASP.NET Core API through `VITE_API_BASE_URL`.

## Local development

From this directory:

```sh
npm ci
npm run dev
```

Create a `.env` file when the API is not running at the default local URL:

```env
VITE_API_BASE_URL=http://localhost:5216/api
```

## Checks and production build

```sh
npm run lint
npm run build
```

For API, database, Docker Compose, and deployment setup, see the [repository README](../README.md), [Docker guide](../DOCKER_README.md), and [deployment guide](../DEPLOYMENT_GUIDE.md).
