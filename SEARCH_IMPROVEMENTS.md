# Friend Search

The current friend search behavior is implemented by `SearchUsersForFriendRequest` in `MemeStreamApi/controller/FriendRequestController.cs` and used by `frontend/src/components/FriendRequest.jsx`.

## Current behavior

- `GET /api/FriendRequest/search-users/{query}` requires authentication and at least two query characters.
- Results exclude the signed-in user and unverified accounts, and are limited to 20 users.
- Matching verified accounts are returned with a `friendshipStatus` and `canSendRequest` value. Friends and users with pending requests are included in results.
- The frontend debounces typing by 500 ms and updates the status immediately after sending a request.
- `GET /api/User/{name}` is a separate verified-user search that does not return friendship status.

The older behavior that hid friends and pending requests has been replaced by status-bearing results. For response examples and test steps, see [ENHANCED_SEARCH_IMPLEMENTATION.md](ENHANCED_SEARCH_IMPLEMENTATION.md).
