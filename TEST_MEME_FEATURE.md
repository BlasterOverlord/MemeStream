# Meme Detection Posting Flow

The post composer checks content before enabling post submission. The API also validates content during post creation when a matching approval from the check endpoint is not cached.

## Flow

1. The user submits text, an image URL, or both to `POST /api/Post/check-meme`.
2. The API runs text, image, or combined Gemini analysis.
3. If the result is a meme, the API returns `isMeme: true` and `canPost: true`, and caches approval for that user and exact content for 10 minutes.
4. The frontend enables submission only when the check result is approved.
5. `POST /api/Post/create` uses the matching cached approval or runs detection again. Non-meme content is rejected.

The approval cache is specific to the authenticated user and a hash of the submitted text and image, so changed content requires a new check.

## Test locally

1. Set `GEMINI_API_KEY` and, optionally, `MODEL_NAME` (`gemini-3.5-flash-lite` by default).
2. Start the API and frontend using the [repository setup instructions](README.md).
3. In the post composer, try text-only, image-only, and combined content.
4. Verify that a positive check enables posting, a negative check does not, and edits to checked content require a new check.
5. Verify the API rejects a create request for non-meme content even when the frontend is bypassed.
