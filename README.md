# DoConnect - Q&A Platform

A comprehensive Question & Answer platform built with Angular frontend and ASP.NET Core Web API backend, featuring real-time notifications, admin approval workflow, and image uploads.

## 🚀 Features

### User Features
- **User Authentication**: Register and login with JWT-based authentication
- **Ask Questions**: Post questions with topics and image attachments
- **Search & Filter**: Search questions by content and filter by topics
- **Answer Questions**: Provide answers with image attachments
- **Like System**: Like questions and answers
- **View Statistics**: See view counts, like counts, and answer counts

### Admin Features
- **Admin Dashboard**: Comprehensive overview with statistics
- **Content Moderation**: Approve/reject questions and answers
- **Real-time Notifications**: Get notified when new content is posted
- **User Management**: View user statistics and activity

### System Features
- **Image Upload**: Support for multiple image uploads
- **Real-time Notifications**: SignalR integration for live updates
- **Search Functionality**: Advanced search with suggestions
- **Topic Management**: Organize content by topics
- **Responsive Design**: Mobile-friendly interface

## 🛠️ Tech Stack

### Backend
- **ASP.NET Core 8.0** - Web API framework
- **Entity Framework Core** - ORM with SQLite database
- **JWT Authentication** - Secure token-based authentication
- **SignalR** - Real-time notifications
- **Swagger** - API documentation
- **FluentValidation** - Input validation
- **BCrypt** - Password hashing

### Frontend
- **Angular 20** - Frontend framework
- **TypeScript** - Type-safe JavaScript
- **RxJS** - Reactive programming
- **SignalR Client** - Real-time communication
- **JWT Decode** - Token management

## 📁 Project Structure

```
DoConnect/
├── DoConnect/                    # Backend API
│   ├── Controllers/             # API Controllers
│   │   ├── AuthController.cs    # Authentication endpoints
│   │   ├── QuestionController.cs # Question management
│   │   ├── AnswerController.cs  # Answer management
│   │   ├── AdminController.cs   # Admin operations
│   │   └── SearchController.cs  # Search functionality
│   ├── Services/                # Business logic services
│   ├── Models/                  # Data models
│   ├── DTOs/                    # Data transfer objects
│   ├── Data/                    # Database context
│   ├── Hubs/                    # SignalR hubs
│   └── Middleware/              # Custom middleware
└── FrontendDoConnect/           # Angular Frontend
    ├── src/app/
    │   ├── components/          # Angular components
    │   │   ├── Auth/            # Authentication components
    │   │   ├── User/            # User-specific components
    │   │   ├── Admin/           # Admin components
    │   │   └── shared/          # Shared components
    │   ├── services/            # Angular services
    │   ├── Model/               # TypeScript models
    │   └── SecureRoute/         # Route guards
```

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- Node.js 18+ and npm
- Visual Studio 2022 or VS Code

### Backend Setup

1. **Navigate to backend directory**:
   ```bash
   cd DoConnect/DoConnect
   ```

2. **Restore packages**:
   ```bash
   dotnet restore
   ```

3. **Update database**:
   ```bash
   dotnet ef database update
   ```

4. **Run the application**:
   ```bash
   dotnet run
   ```

   The API will be available at `https://localhost:5122`

### Frontend Setup

1. **Navigate to frontend directory**:
   ```bash
   cd FrontendDoConnect
   ```

2. **Install dependencies**:
   ```bash
   npm install
   ```

3. **Install SignalR package**:
   ```bash
   npm install @microsoft/signalr
   ```

4. **Run the application**:
   ```bash
   npm start
   ```

   The frontend will be available at `http://localhost:4200`

## 📚 API Documentation

Once the backend is running, you can access the Swagger documentation at:
`https://localhost:5122/swagger`

### Key API Endpoints

#### Authentication
- `POST /api/Auth/register` - User registration
- `POST /api/Auth/login` - User login

#### Questions
- `GET /api/Question` - Get approved questions
- `POST /api/Question` - Create new question
- `GET /api/Question/{id}` - Get specific question
- `POST /api/Question/{id}/like` - Like/unlike question

#### Answers
- `GET /api/Answer/question/{questionId}` - Get answers for question
- `POST /api/Answer` - Create new answer
- `POST /api/Answer/{id}/like` - Like/unlike answer

#### Admin
- `GET /api/Admin/pending-questions` - Get pending questions
- `GET /api/Admin/pending-answers` - Get pending answers
- `POST /api/Admin/approve-question/{id}` - Approve question
- `POST /api/Admin/reject-question/{id}` - Reject question
- `POST /api/Admin/approve-answer/{id}` - Approve answer
- `POST /api/Admin/reject-answer/{id}` - Reject answer
- `GET /api/Admin/dashboard-stats` - Get dashboard statistics

#### Search
- `GET /api/Search/questions` - Search questions
- `GET /api/Search/topics` - Get popular topics
- `GET /api/Search/suggestions` - Get search suggestions

## 🔧 Configuration

### Backend Configuration

Update `appsettings.json` for database connection and JWT settings:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=DoConnect.db"
  },
  "JwtSettings": {
    "SecretKey": "YourSecretKeyHere",
    "Issuer": "DoConnect",
    "Audience": "DoConnectUsers",
    "ExpiryMinutes": 60
  }
}
```

### Frontend Configuration

Update the base URL in services if needed:
```typescript
private baseURL = "http://localhost:5122/api"
```

## 🎯 User Roles

### User Role
- Can ask questions
- Can answer questions
- Can like content
- Can search and browse approved content

### Admin Role
- All user permissions
- Can approve/reject questions and answers
- Can view dashboard statistics
- Receives real-time notifications

## 🔐 Security Features

- JWT-based authentication
- Password hashing with BCrypt
- Role-based authorization
- Input validation with FluentValidation
- CORS configuration for frontend integration

## 📱 Real-time Features

- SignalR integration for live notifications
- Admin notifications for new content
- User notifications for content approval

## 🖼️ Image Upload

- Support for multiple image uploads
- Image validation (type and size)
- Organized storage in uploads directory
- Image serving through static files

## 🧪 Testing

### Backend Testing
```bash
dotnet test
```

### Frontend Testing
```bash
npm test
```

## 📈 Performance Features

- Pagination for large datasets
- Efficient database queries with Entity Framework
- Image optimization
- Lazy loading for answers

## 🚀 Deployment

### Backend Deployment
1. Build the application: `dotnet build --configuration Release`
2. Publish: `dotnet publish --configuration Release`
3. Deploy to your hosting platform

### Frontend Deployment
1. Build: `ng build --prod`
2. Deploy the `dist` folder to your web server

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License.

## 🆘 Support

For support and questions, please create an issue in the repository.

## 🔄 Version History

- **v1.0.0** - Initial release with core Q&A functionality
- **v1.1.0** - Added real-time notifications and admin dashboard
- **v1.2.0** - Enhanced search functionality and image uploads
- **v1.3.0** - Improved UI/UX and performance optimizations
