# Real-Time Messaging and Notifications

## Current application wiring

- The API maps `ChatHub` at `/chathub` and `NotificationHub` at `/notificationhub` in `MemeStreamApi/Program.cs`.
- The frontend mounts `NotificationProvider` from `frontend/context/NotificationContext.jsx` in `frontend/src/main.jsx`.
- Chat components use `frontend/src/services/signalRService.js`.

`frontend/src/services/enhancedSignalRService.js` and `frontend/context/EnhancedNotificationContext.jsx` are present but are not wired into the main application. Treat them as optional implementation experiments; the migration snippets and performance claims in the previous version of this guide did not describe the active app.

## Testing utility

`frontend/src/utils/WebSocketTester.js` can compare the original and enhanced client services during development. It is a utility, not an automated test suite; the frontend package does not define a test script.

When changing real-time behavior, keep the frontend connection URLs and callbacks consistent with the hub routes and methods registered by the API.
