# 🤣 MemeStream - Social Meme Platform

![MemeStream Banner](MemeStreamApi/assets/MemeStream.png)

MemeStream is a social platform for sharing memes, with friend and group messaging, notifications, Gemini-powered meme analysis, and a points-based comedy ranking system.

## ✨ Features

### 🎯 Core Social Features
- **Personalized Feed** - Score-based content distribution with friend prioritization and discovery
- **Real-time Chat** - Individual and group messaging with SignalR
- **Friend System** - Send/accept friend requests with comprehensive management
- **Meme Detection** - AI-powered content validation using Google Gemini
- **Points System** - LaughScore ranking based on engagement and humor
- **Live Notifications** - Real-time alerts for all platform activities

### 🤖 AI & Intelligence
- **Content Validation** - Automatic meme detection and quality scoring
- **Feed Curation** - Score-based algorithm balances friend content with discovery
- **Engagement Analysis** - Sophisticated scoring system for comedy ranking
- **Content Quality Signals** - Length optimization and media content bonuses

### 💬 Communication
- **Private Messaging** - One-on-one conversations with read receipts
- **Group Chats** - Create and manage group conversations
- **Real-time Updates** - Instant message delivery and notifications
- **File Sharing** - Image and media sharing in conversations

### 🏆 Gamification
- **LaughScore Points** - Earn points for reactions, shares, and comments
- **Comedy Rankings** - 8-tier system from "Meme Newbie" to "Meme Legend"
- **Leaderboards** - Platform-wide comedy rankings

## 🛠️ Tech Stack

### Backend (.NET 10)
- **Framework**: ASP.NET Core Web API
- **Database**: PostgreSQL with Entity Framework Core
- **Authentication**: JWT Bearer tokens with BCrypt password hashing
- **Real-time**: SignalR for live messaging and notifications
- **AI Integration**: Google Gemini API for meme detection
- **Email**: Brevo API for verification and notifications
- **Architecture**: ASP.NET Core API organized into controllers, services, and data layers

### Frontend (React 19)
- **Framework**: React 19 with Vite build tool
- **Routing**: React Router v7 for navigation
- **State Management**: React Query for server state + Context API
- **Styling**: Tailwind CSS with DaisyUI components
- **Real-time**: SignalR client for live updates
- **HTTP Client**: Axios with interceptors for API communication
- **Notifications**: React Hot Toast for user feedback

### Database Schema
- **Users**: Authentication, profiles, and preferences
- **Posts**: Memes with metadata and engagement tracking
- **Social**: Friends, reactions, comments, and shares
- **Messaging**: Private and group chat system
- **Notifications**: Real-time notification management

### DevOps & Deployment
- **Containerization**: Docker containers for both frontend and backend
- **Orchestration**: Docker Compose for local development
- **Cloud Deployment**: Render.com with managed PostgreSQL
- **CI/CD**: Automated deployments from GitHub

## 🚀 Quick Start

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 22+](https://nodejs.org/)
- [PostgreSQL 15+](https://www.postgresql.org/) (or a hosted PostgreSQL database)
- [Docker](https://www.docker.com/) (optional)

### 🐳 Docker Compose Setup (Optional)

1. **Clone the repository**
   ```bash
   git clone https://github.com/BlasterOverlord/MemeStream.git
   cd MemeStream
   ```

2. **Create your local Compose environment file**
   ```powershell
   Copy-Item .env.example .env
   ```
   Edit `.env` and replace the local database password and JWT key placeholders. Do not commit `.env`.

3. **Start with Docker Compose**
   ```bash
   docker compose up --build
   ```

4. **Access the application**
   - Frontend: http://localhost:5173
   - Backend API: http://localhost:5216
   - Swagger UI: http://localhost:5216/swagger

### 🔧 Local Development Setup

#### Backend Setup
```bash
cd MemeStreamApi
copy .env.example .env
# Edit .env with a PostgreSQL connection string and a private JWT key.
dotnet restore
dotnet run
```
The API applies EF Core migrations when it starts. Use a local PostgreSQL instance or a separate development database.

#### Frontend Setup
```bash
cd frontend
npm ci
npm run dev
```

### 📋 Environment Configuration

#### Backend (.env in MemeStreamApi/)
```env
ConnectionStrings__MemeStreamDb=Host=localhost;Port=5432;Database=MemeStream;Username=postgres;Password=your-local-password
Jwt__Key=replace-with-a-private-random-value-at-least-32-characters
Jwt__Issuer=http://localhost:5216
Jwt__Audience=http://localhost:5173
GEMINI_API_KEY=
MODEL_NAME=gemini-3.5-flash-lite
FRONTEND_URL=http://localhost:5173
ASPNETCORE_ENVIRONMENT=Development
```
See `MemeStreamApi/.env.example` for the optional Brevo email settings (`BREVO_API_KEY`, `SENDER_EMAIL`, and `SENDER_NAME`). Keep actual credentials out of Git.

#### Frontend (.env in frontend/)
```env
VITE_API_BASE_URL=http://localhost:5216/api
```

## 📁 Project Structure

```
MemeStream/
├── 🔧 Configuration & Deployment
│   ├── docker-compose.yml          # Docker orchestration
│   ├── DEPLOYMENT_GUIDE.md         # Production deployment guide
│   ├── DOCKER_README.md           # Docker setup instructions
│   └── render.yaml                # Render.com deployment config
│
├── 🗄️ MemeStreamApi/              # Backend .NET Core API
│   ├── controller/                # API controllers
│   │   ├── UserController.cs      # User management
│   │   ├── PostController.cs      # Meme posts with enhanced algorithm
│   │   ├── ChatController.cs      # Real-time messaging
│   │   ├── FriendRequestController.cs # Social connections
│   │   ├── NotificationController.cs  # Real-time notifications
│   │   └── MemeDetectorController.cs  # AI content validation
│   ├── model/                     # Data models and DTOs
│   ├── services/                  # Business logic layer
│   ├── data/                      # Entity Framework context
│   ├── hubs/                      # SignalR hubs for real-time features
│   └── Migrations/                # Database migrations
│
├── 🎨 frontend/                   # React Frontend Application
│   ├── src/
│   │   ├── components/            # Reusable UI components
│   │   │   ├── Feed.jsx          # Enhanced feed with seen posts tracking
│   │   │   ├── PostCard.jsx      # Meme post display
│   │   │   ├── Chat/             # Messaging components
│   │   │   └── Navbar.jsx        # Navigation
│   │   ├── Pages/                # Route components
│   │   │   ├── HomePage.jsx      # Main feed
│   │   │   ├── ProfilePage.jsx   # User profiles with LaughScore
│   │   │   ├── FriendsPage.jsx   # Friend management
│   │   │   └── *ChatPage.jsx     # Messaging interfaces
│   │   ├── hooks/                # Custom React hooks
│   │   │   ├── useEnhancedFeed.js # Smart feed management
│   │   │   └── useFeedQuery.js   # React Query hooks
│   │   ├── services/             # API communication
│   │   ├── context/              # React Context providers
│   │   └── utils/                # Helper functions
│   └── public/                   # Static assets
│
└── 📚 Documentation/
    ├── FEED_ALGORITHM.md          # Comprehensive feed algorithm docs
    ├── MEME_DETECTION_ALGORITHM.md # AI content validation system
    ├── NOTIFICATION_SYSTEM_COMPREHENSIVE.md # Real-time notifications
    ├── MEME_POINTS_SYSTEM.md      # LaughScore comedy ranking
    └── PERFORMANCE_OPTIMIZATIONS.md # System optimizations
```

## 🔥 Key Algorithms & Systems

### 🧠 Personalized Feed
- **Scoring**: Balances friend content, recency, engagement, and discovery
- **Diversity**: Mixes authors, shared posts, media, and engagement levels
- **Pagination**: Loads up to 25 posts per page by default
- **Seen Posts**: The frontend tracks seen posts locally and can prioritize unseen items

### 🤖 AI Meme Detection
- **Google Gemini Integration**: Advanced content analysis
- **Analysis**: Meme classification, humor scoring, sentiment, and meme references
- **Content Validation**: Provides analysis during meme posting
- **Real-time Processing**: Instant feedback during post creation

### 🏆 LaughScore Points System
- **Unique User Interactions**: Reactions (5pts), Shares (3pts), Comments (2pts)
- **8-Tier Ranking System**: From "Meme Newbie" to "Meme Legend"
- **Score Updates**: Scores are recalculated after engagement changes
- **Anti-Gaming Measures**: Spam prevention and authentic engagement

### 📱 Real-time Communication
- **SignalR Integration**: Bi-directional real-time communication
- **Message Delivery**: Instant messaging with read receipts
- **Live Notifications**: Real-time alerts for all platform activities
- **Group Management**: Dynamic group creation and management

## 🛡️ Security Features

- **JWT Authentication**: Secure token-based authentication
- **Password Security**: BCrypt hashing with salt
- **CORS Protection**: Configured cross-origin resource sharing
- **Input Validation**: Comprehensive data validation
- **SQL Injection Protection**: Entity Framework parameterized queries

## 📊 Performance Optimizations

### Frontend Optimizations
- **Virtual Scrolling**: Handles thousands of posts efficiently
- **React Query Caching**: Smart server state management
- **Lazy Loading**: On-demand component and image loading
- **Memoization**: Optimized re-rendering with React.memo
- **Code Splitting**: Bundled optimization with Vite

### Backend Optimizations
- **Database Indexing**: Optimized query performance
- **Connection Pooling**: Efficient database connections
- **Caching**: In-memory cache for the LaughScore leaderboard
- **Async Operations**: Non-blocking I/O operations
- **Pagination**: Efficient data loading (25 posts/page)

## 🌐 API Endpoints

### Authentication
- `POST /api/User/register` - User registration
- `POST /api/User/login` - User authentication
- `GET /api/User/profile` - Get user profile

### Social Features
- `GET /api/Post/feed` - Enhanced personalized feed
- `POST /api/Post/create` - Create new meme post
- `POST /api/Reaction/create` - Add reaction to post
- `GET /api/FriendRequest/get/friends` - Get friends list

### Real-time Features
- `SignalR Hub: /notificationhub` - Live notifications
- `SignalR Hub: /chathub` - Real-time messaging

### AI Features
- `POST /api/MemeDetector/analyze` - Content analysis
- `GET /api/LaughScore/user/{id}` - Get user comedy score

## 🎯 Unique Features

### 1. **Content Distribution**
Score-based feed balancing friend content with platform discovery, using:
- Recency and engagement scoring
- Content quality signals
- Media content bonuses
- Peak hours optimization
- Sophisticated diversity mixing

### 2. **Comedy Gamification**
Comprehensive points system that measures and rewards humor:
- Unique user interaction tracking
- 8-tier comedy ranking system
- Comedy leaderboards
- Community recognition

### 3. **AI Meme Analysis**
Google Gemini analyzes text and images to:
- Classify whether content appears to be a meme
- Return humor, sentiment, and reference analysis
- Provide feedback during post creation

### 4. **Real-time Social Experience**
Seamless real-time interactions across the platform:
- Instant messaging with groups
- Live notification system
- Real-time engagement tracking
- Dynamic content updates

## 🧪 Testing

### Backend Testing
```bash
cd MemeStreamApi
dotnet build
```

### Frontend Testing
```bash
cd frontend
npm run lint
npm run build
```

There are currently no automated test projects or frontend test script. Smoke-test registration, login, posting, and other configured features in the running app.

## 📝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

### Development Guidelines
- Follow existing code style and conventions
- Add tests for new features
- Update documentation for API changes
- Ensure all tests pass before submitting PR

## 🚀 Deployment

### Production Deployment (Render.com)
See detailed [DEPLOYMENT_GUIDE.md](DEPLOYMENT_GUIDE.md) for step-by-step instructions.

Quick deployment checklist:
1. Set up a managed PostgreSQL database
2. Deploy backend API to Render
3. Deploy frontend to Render
4. Configure environment variables
5. Test all functionality

Use Docker Compose for local development. For production deployment, follow [DEPLOYMENT_GUIDE.md](DEPLOYMENT_GUIDE.md).

## 🔧 Configuration

### Backend Environment Variables
```env
ConnectionStrings__MemeStreamDb=Host=localhost;Port=5432;Database=MemeStream;Username=postgres;Password=<your-local-password>
Jwt__Key=<private-random-value-at-least-32-characters>
Jwt__Issuer=http://localhost:5216
Jwt__Audience=http://localhost:5173
GEMINI_API_KEY=<your-gemini-api-key>
MODEL_NAME=gemini-3.5-flash-lite
BREVO_API_KEY=<optional-brevo-api-key>
SENDER_EMAIL=<optional-verified-sender-address>
```
Configuration is read from environment variables (or the API's `.env` file); Gemini settings are not read from an `appsettings.json` `GeminiAI` section. See the [API environment template](MemeStreamApi/.env.example) and [deployment guide](DEPLOYMENT_GUIDE.md). Do not commit credentials.

### Frontend Configuration (frontend/.env)
```env
VITE_API_BASE_URL=http://localhost:5216/api
```

## 🤝 Community

- **GitHub Issues**: Bug reports and feature requests

## 📄 License

There is currently no `LICENSE` file in the repository.

## 🙏 Acknowledgments

- **Google Gemini AI** - Content analysis and meme detection
- **React Community** - Amazing frontend framework and ecosystem
- **ASP.NET Core Team** - Robust backend framework
- **SignalR** - Real-time communication capabilities
- **Tailwind CSS** - Beautiful and efficient styling
- **React Query** - Excellent server state management

## 📧 Contact

- **Project Repository**: [BlasterOverlord/MemeStream](https://github.com/BlasterOverlord/MemeStream)

---

**Built with ❤️ for the meme community**

*MemeStream - Where humor meets technology. Share laughs, build connections, and climb the comedy leaderboard!* 🚀✨
