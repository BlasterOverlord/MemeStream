# Notifications

This page describes the notification API and frontend wiring currently present in the repository. The controller and service are the source of truth for behavior.

## Architecture

- The API exposes authenticated notification routes through `NotificationController`.
- Notification records and per-user preferences are stored through Entity Framework Core.
- The API maps the SignalR hub at `/notificationhub`.
- The frontend mounts `NotificationProvider` in `frontend/src/main.jsx`; it manages notification state and the SignalR connection.

## Notification records

`Notification` stores a recipient, type, message, optional title, related user/post/comment IDs, optional action URL, read/deleted state, priority, and timestamps.

`NotificationPreference` stores per-user flags for in-app, email, and push preferences, along with type-specific preferences. The presence of these preference fields alone does not mean that email or browser-push delivery is implemented; check the current service before relying on those channels.

## API

All routes below require a JWT:

| Method | Route | Purpose |
| --- | --- | --- |
| `GET` | `/api/Notification?page=1&pageSize=20&unreadOnly=false` | Get a page of notifications and unread count |
| `GET` | `/api/Notification/recent?count=5` | Get recent notifications |
| `GET` | `/api/Notification/unread-count` | Get unread count |
| `PUT` | `/api/Notification/{id}/read` | Mark one notification as read |
| `PUT` | `/api/Notification/read-all` | Mark all notifications as read |
| `DELETE` | `/api/Notification/{id}` | Delete one notification |
| `DELETE` | `/api/Notification` | Delete all notifications |
| `GET` | `/api/Notification/preferences` | Get the current user's preferences |
| `PUT` | `/api/Notification/preferences` | Update the current user's preferences |
| `POST` | `/api/Notification/test` | Create a test notification for the current user |

Use the authenticated test route to verify persistence and frontend display. For connection behavior, see [WEBSOCKET_ENHANCEMENT_GUIDE.md](WEBSOCKET_ENHANCEMENT_GUIDE.md).
