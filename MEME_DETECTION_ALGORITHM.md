# MemeStream Meme Detection Algorithm

## Overview

MemeStream implements a comprehensive, multi-modal AI-powered meme detection system that analyzes both text and images to determine if content qualifies as meme material. The system uses Google's Gemini AI API for natural language processing and computer vision analysis.

## System Architecture

### Backend Components (.NET Core API)
- **MemeDetectionService** (`MemeStreamApi/services/MemeDetectionService.cs`): Core service implementing meme analysis logic
- **MemeDetectorController** (`MemeStreamApi/controller/MemeDetectorController.cs`): API endpoints for meme detection
- **PostController** (`MemeStreamApi/controller/PostController.cs`): Integration with post creation workflow
- **Data Models**: Request/response models for structured communication

### Frontend Components (React)
- **MemeDetector.jsx**: Standalone meme analysis interface
- **Post.jsx**: Post creation component with integrated meme validation
- **ImageUpload**: Image handling component for visual content

## Detection Modes

The system supports three distinct analysis modes:

### 1. Text Analysis Mode
- **Endpoint**: `/api/MemeDetector/analyze-text`
- **Purpose**: Analyzes text content for meme characteristics
- **Input**: Text content, optional language specification
- **Features**:
  - Multi-language support (13+ languages)
  - Automatic language detection
  - Cultural context analysis
  - Humor scoring (0-10 scale)
  - Sentiment analysis
  - Meme reference identification

### 2. Image Analysis Mode
- **Endpoint**: `/api/MemeDetector/analyze-image`
- **Purpose**: Analyzes visual content for meme elements
- **Input**: Image URL (Cloudinary-hosted images)
- **Features**:
  - Visual meme template recognition
  - OCR text extraction from images
  - Reaction face detection
  - Meme format identification (macro, template, rage comic, etc.)
  - Object detection
  - Visual humor scoring

### 3. Combined Analysis Mode
- **Endpoint**: `/api/MemeDetector/analyze-combined`
- **Purpose**: Holistic analysis of text + image content
- **Input**: Both text and image URL
- **Features**:
  - Text-image alignment scoring
  - Synergy analysis between visual and textual elements
  - Comprehensive meme classification
  - Enhanced accuracy through multi-modal input

## Algorithm Workflow

### Phase 1: Input Processing and Routing
```
User Input → Detection Mode Selection → API Routing
├── Text Only → Text Analysis Mode
├── Image Only → Image Analysis Mode
└── Text + Image → Combined Analysis Mode
```

### Phase 2: AI-Powered Analysis

#### Text Analysis Process:
1. **Language Detection**: Auto-detect or use specified language
2. **Prompt Engineering**: Create structured analysis prompt
3. **Gemini API Call**: Send to Google Gemini AI for processing
4. **Response Parsing**: Extract JSON-formatted analysis results

#### Image Analysis Process:
1. **Image Download**: Fetch image from Cloudinary URL
2. **Base64 Conversion**: Convert image for Gemini API consumption
3. **Visual Analysis**: Process through Gemini Vision model
4. **OCR & Object Detection**: Extract text and identify visual elements
5. **Meme Template Recognition**: Identify known meme formats

#### Combined Analysis Process:
1. **Individual Analysis**: Run text and image analysis sequentially
2. **Correlation Analysis**: Evaluate text-image relationship
3. **Synergy Scoring**: Calculate combined meme potential
4. **Unified Results**: Merge findings into comprehensive assessment

### Phase 3: Result Generation

The system generates structured results including:

```json
{
  "isMeme": boolean,
  "memeProbability": 0.0-1.0,
  "humorScore": 0.0-10.0,
  "sentiment": "positive|negative|neutral",
  "detectedLanguage": "string",
  "memeReferences": ["array of references"],
  "culturalContexts": ["array of contexts"],
  "keywords": ["array of keywords"],
  "analysis": "detailed explanation",
  "imageAnalysis": {
    "containsMemeElements": boolean,
    "visualHumorScore": 0.0-10.0,
    "detectedObjects": ["array"],
    "detectedText": ["OCR results"],
    "visualMemeTypes": ["template types"],
    "textImageAlignment": 0.0-1.0
  }
}
```

## Quality Assurance Features

### API Key Management & Resilience
- **Multi-Key Support**: Reads up to 20 Gemini API keys for rate-limit retries
- **Automatic Rotation**: Tries another configured key after a rate-limit response
- **Retry Logic**: Exponential backoff for retryable failures
- **Error Handling**: Returns an analysis error when the API call cannot complete

### Content Validation Pipeline
1. **Pre-Analysis Validation**: Ensure content exists before processing
2. **Meme Threshold Enforcement**: Block non-meme content from posting
3. **Real-time Feedback**: Immediate validation in post creation UI
4. **Analysis Mode Transparency**: Show users which analysis type was used

## User Experience Flow

### Post Creation Workflow:
1. **Content Input**: User enters text and/or uploads image
2. **Vibe Check**: User clicks "Check the Vibe" button
3. **Real-time Analysis**: System analyzes content via appropriate mode
4. **Visual Feedback**: Results displayed with mode indicator:
   - 📝 Text Analysis
   - 🖼️ Image Analysis  
   - 🎯 Combined Analysis
5. **Post Permission**: "Drop the Fire" button enabled only for confirmed memes
6. **Content Enforcement**: Server-side validation prevents non-meme posts

### Standalone Analysis Tool:
- **Multi-language Testing**: Sample texts in 13 languages
- **Detailed Results**: Comprehensive analysis breakdown
- **Visual Metrics**: Color-coded probability and humor scores
- **Cultural Insights**: Meme references and cultural contexts

## Technical Implementation Details

### API Infrastructure
- **Base URL**: `/api/MemeDetector/`
- **Authentication**: JWT token-based for post integration
- **Response Format**: Standardized JSON with success/error handling
- **Rate Limiting**: Provider quotas are handled with retries and key rotation; the API does not implement a separate request throttle

### AI Model Configuration
- **Model**: Google Gemini 3.5 Flash Lite (`MODEL_NAME`, default)
- **Temperature**: 0.3 (consistent, focused responses)
- **Max Tokens**: 2048
- **Top-K**: 40, Top-P: 0.95

### Prompt Engineering Strategy
- **Structured Prompts**: JSON-only response format
- **Cultural Awareness**: Language-specific humor patterns
- **Comprehensive Criteria**: Multi-faceted meme characteristics analysis
- **Context Preservation**: Detailed analysis explanations

## Supported Languages & Cultures
- English, Spanish, French, German, Japanese, Korean
- Italian, Portuguese, Russian, Arabic, Hindi, Chinese
- Auto-detection for unsupported languages
- Cultural context analysis for regional humor styles

## Integration Points

### Post System Integration (`PostController.cs:33-101`)
- **Mandatory Validation**: All posts must pass meme detection
- **Error Handling**: Specific error messages for non-meme content
- **Approval Cache**: A successful vibe check is cached for 10 minutes for the signed-in user and exact text/image; analysis metadata is not saved with the post

### Frontend Integration
- **Real-time Validation**: Immediate feedback during content creation
- **Progressive Enhancement**: Optional standalone analysis tool
- **Mobile Responsive**: Optimized for mobile post creation workflow

## Error Handling & Fallbacks

### API Failure Scenarios:
1. **No API Keys**: Clear error message to configure environment
2. **Rate Limits**: Automatic key rotation and retry
3. **Network Issues**: Timeout handling with user feedback
4. **Parse Errors**: Fallback responses with basic classification

### Content Validation:
- **Empty Content**: Require either text or image input
- **Invalid URLs**: Validation of image URLs before processing
- **Large Images**: Cloudinary optimization for API compatibility

## Performance Considerations

### Optimization Features:
- **Combined Analysis**: Text and image analysis run sequentially
- **Caching**: A successful post approval is cached for 10 minutes; general analysis responses are not cached
- **Image Processing**: Cloudinary image URLs are resized before download and converted to base64

### Monitoring & Logging:
- **Request Tracking**: API key usage and rotation logging
- **Error Monitoring**: Detailed exception logging with stack traces

## Security & Privacy

### Data Handling:
- **Analysis Results**: Returned to the caller; not stored as separate analysis records
- **API Key Security**: Environment variable-based key management
- **Image Processing**: Temporary base64 conversion, no local storage
- **User Content**: Analyzed content sent to Google Gemini (per ToS)

### Access Control:
- **Authentication Required**: JWT tokens for post creation endpoints
- **Provider Quotas**: Rate-limit responses trigger retry and key rotation; no application-wide request throttle is configured
- **Input Validation**: Required analysis inputs are checked by the API

## Future Enhancement Opportunities

### Technical Improvements:
1. **Result Caching**: Redis/memory cache for repeat analyses
2. **Custom Models**: Fine-tuned models for specific meme types
3. **Batch Processing**: Analyze multiple posts simultaneously
4. **Real-time Streaming**: WebSocket-based live analysis

### Feature Expansions:
1. **Video Analysis**: Support for TikTok-style video memes
2. **Audio Processing**: Meme sound/music detection
3. **Trend Integration**: Real-time meme trend awareness
4. **Community Feedback**: User voting on analysis accuracy

### Analytics & Insights:
1. **Meme Trends**: Platform-wide meme pattern analysis
2. **User Preferences**: Personalized meme recommendation
3. **Cultural Mapping**: Geographic meme distribution analysis
4. **Content Moderation**: Automated inappropriate content detection

## Conclusion

MemeStream's meme detection algorithm represents a sophisticated, multi-modal approach to content classification that combines cutting-edge AI technology with user-friendly interfaces. The system's three-mode analysis (text, image, combined) ensures comprehensive coverage of meme content types while maintaining high accuracy and performance standards.

The algorithm's integration into both the post creation workflow and standalone analysis tools provides users with immediate feedback and content validation, ensuring that only genuine meme content reaches the platform while educating users about meme characteristics across different languages and cultural contexts.