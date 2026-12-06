# Feed Algorithm

The feed is assembled and scored by `GetFeed` in [PostController.cs](MemeStreamApi/controller/PostController.cs). The implementation is the source of truth for scoring weights.

## Request and candidate selection

`GET /api/Post/feed` requires authentication. `page` defaults to `1`, and `pageSize` defaults to `25` (bounded to 1–100). The API loads a bounded candidate window, combines regular posts and shared posts, scores and diversifies them, then applies pagination.

- Regular posts authored by the requesting user are excluded.
- Shares made by the requesting user and shares of the requesting user's posts are excluded.
- Accepted friend relationships determine the friend signal. Shared posts use the sharer's friendship status.
- Engagement score counts reactions and comments; shares are included as feed entries but do not add to that score.

## Scoring

Each candidate starts with a base score. The score then accounts for:

- Friend relationship and recent friend activity
- Age of the post or share
- Reaction and comment engagement, using logarithmic scaling and engagement thresholds
- Content length and whether text contains a question mark
- Presence of an image
- Discovery engagement for non-friend content
- UTC posting hour and extra momentum for very recent posts

The exact thresholds and weights are implemented in `CalculateFeedScore`; this guide intentionally avoids duplicating constants that may change.

## Diversity and pagination

After score ordering, the diversity pass considers recent authors and sharers, image/text alternation, friend/non-friend mix, and high-engagement repetition. It adjusts candidate scores to prefer variety, while allowing a recent author when the score warrants it. If no candidate meets the selection check, it chooses the highest-scoring available alternative within 25% of the top score when one exists.

Pagination is applied after diversity selection. The response includes the selected posts, their score and engagement fields, interaction state, and the requested page information.

## Frontend behavior

The feed uses TanStack Query infinite pagination. The enhanced feed hook uses pages of 25, keeps query data fresh for 2 minutes and cached for 5 minutes, and orders locally unseen posts ahead of seen posts. Seen-post tracking is client-side; it does not change the server's scoring or candidate selection.

The main implementation is in [useEnhancedFeed.js](frontend/src/hooks/useEnhancedFeed.js), [feedService.js](frontend/src/services/feedService.js), and [VirtualScrollFeed.jsx](frontend/src/components/VirtualScrollFeed.jsx).
