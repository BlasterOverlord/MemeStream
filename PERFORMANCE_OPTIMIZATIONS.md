# Performance Notes

This document describes performance-related behavior currently present in the repository. It does not claim benchmark results; actual performance depends on the build, data, and deployment environment.

## Frontend

- `LazyImage` defers image loading until images are near the viewport. It is used by post cards.
- `VirtualScrollFeed` renders a window of feed items with three buffered items on either side. It estimates each card at 600px and requests more posts near the end of the scroll area.
- Feed queries use TanStack Query infinite pagination. The hooks set a 2-minute stale time and 5-minute cache retention; feed queries do not refetch on window focus.
- `vite.config.js` splits common libraries into chunks and minifies production builds with esbuild.

## Backend

- ASP.NET response compression is enabled for HTTPS and uses gzip and Brotli providers.
- Entity Framework indexes are configured in `MemeStreamDbContext`; check the model configuration and migrations for the current index set.
- Feed candidates are bounded before in-memory scoring and diversity selection. See [FEED_ALGORITHM.md](FEED_ALGORITHM.md) for the current behavior.

## Measuring changes

Run `npm run build` in `frontend` to inspect the current production bundle. Use browser developer tools to compare network transfer sizes and rendering, and database query logs to investigate slow queries. Record environment and workload details before comparing measurements.
