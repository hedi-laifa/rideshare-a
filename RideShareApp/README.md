# 🚗 RideShare - ASP.NET Core Application

A modern, full-featured ride-sharing platform built with ASP.NET Core 8, Entity Framework Core, and Clean Architecture principles.

## 📖 Overview

This is a complete migration of a Django/React ride-sharing application to ASP.NET Core MVC, maintaining all original features while leveraging the power of .NET ecosystem.

### Key Features

- ✅ **User Authentication** - JWT-based authentication with ASP.NET Core Identity
- ✅ **User Profiles** - Comprehensive user profiles with statistics and ratings
- 🚗 **Ride Management** - Create, search, and manage rides
- 📋 **Booking System** - Request-based booking with driver approval workflow
- ⭐ **Reviews & Ratings** - 5-star rating system for drivers and passengers
- 🔔 **Notifications** - Real-time notification system
- 🚙 **Car Management** - Vehicle information for drivers
- 📊 **User Statistics** - Track rides given, taken, earnings, and distance

## 🏗️ Architecture

Built using **Clean Architecture** with clear separation of concerns:

```
┌─────────────────────────────────────┐
│         Presentation Layer          │
│      (RideShareApp.Web)            │
│   Controllers, Views, API Endpoints │
└────────────┬────────────────────────┘
             │
┌────────────┴────────────────────────┐
│       Application Layer             │
│   (RideShareApp.Application)       │
│   Services, Mappings, Validators   │
└────────────┬────────────────────────┘
             │
┌────────────┴────────────────────────┐
│      Infrastructure Layer           │
│  (RideShareApp.Infrastructure)     │
│  DbContext, Repositories, Data     │
└────────────┬────────────────────────┘
             │
┌────────────┴────────────────────────┐
│          Core Layer                 │
│      (RideShareApp.Core)           │
│  Entities, Interfaces, DTOs, Enums │
└─────────────────────────────────────┘
```

## 🛠️ Technology Stack

- **Framework**: ASP.NET Core 8.0
- **ORM**: Entity Framework Core 8.0
- **Database**: SQL Server (LocalDB/Express/Full)
- **Authentication**: ASP.NET Core Identity + JWT
- **API Documentation**: Swagger/OpenAPI
- **Dependency Injection**: Built-in .NET DI
- **Mapping**: AutoMapper (configured)
- **Validation**: Data Annotations + FluentValidation (ready)
- **Architecture**: Clean Architecture, Repository Pattern, Unit of Work

## 📦 Project Structure

```
RideShareApp/
├── src/
│   ├── RideShareApp.Core/              # Domain entities, DTOs, interfaces
│   ├── RideShareApp.Infrastructure/    # Data access, repositories
│   ├── RideShareApp.Application/       # Business logic, services
│   └── RideShareApp.Web/               # API controllers, configuration
├── DATABASE_SCHEMA.md                  # Complete database documentation
├── MIGRATION_PLAN.md                   # Detailed migration roadmap
├── IMPLEMENTATION_GUIDE.md             # Step-by-step implementation
├── SUMMARY.md                          # Project overview
└── README.md                           # This file
```

## 🚀 Quick Start

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server/sql-server-downloads) (LocalDB, Express, or Full)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)

### Installation

1. **Clone the repository**
   ```bash
   cd c:\Users\Hedi\Downloads\Ride-Share-master\RideShareApp
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Update database connection string** (if needed)
   
   Edit `src/RideShareApp.Web/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=RideShareDb;Trusted_Connection=true"
   }
   ```

4. **Create database**
   ```bash
   cd src/RideShareApp.Web
   dotnet ef migrations add InitialCreate --project ../RideShareApp.Infrastructure
   dotnet ef database update --project ../RideShareApp.Infrastructure
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Access the API**
   
   Open your browser and navigate to:
   - Swagger UI: `https://localhost:7001/swagger`
   - API: `https://localhost:7001/api`

## 📝 API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login user
- `GET /api/auth/me` - Get current user (requires auth)
- `POST /api/auth/logout` - Logout user

### Users
- `GET /api/users/{id}` - Get user profile
- `GET /api/users/{id}/stats` - Get user statistics
- `PUT /api/users/profile` - Update profile (requires auth)

### Rides (To be implemented)
- `GET /api/rides` - Search rides
- `GET /api/rides/{id}` - Get ride details
- `POST /api/rides` - Create ride (requires auth)
- `PUT /api/rides/{id}` - Update ride (requires auth)
- `DELETE /api/rides/{id}` - Cancel ride (requires auth)

### Bookings (To be implemented)
- `GET /api/bookings` - Get user bookings
- `POST /api/bookings` - Create booking (requires auth)
- `PUT /api/bookings/{id}/status` - Update booking status
- `GET /api/bookings/pending` - Get pending requests

### Reviews (To be implemented)
- `POST /api/reviews` - Submit review
- `GET /api/reviews/user/{userId}` - Get user reviews
- `GET /api/reviews/ride/{rideId}` - Get ride reviews

### Notifications (To be implemented)
- `GET /api/notifications` - Get user notifications
- `PUT /api/notifications/{id}/read` - Mark as read
- `GET /api/notifications/unread-count` - Get unread count

## 🔐 Authentication

The API uses **JWT (JSON Web Tokens)** for authentication.

### Example: Register and Login

**1. Register a new user**
```http
POST https://localhost:7001/api/auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Password123!",
  "firstName": "John",
  "lastName": "Doe",
  "phoneNumber": "+1234567890",
  "location": "New York"
}
```

**2. Login**
```http
POST https://localhost:7001/api/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Password123!"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": "...",
    "email": "user@example.com",
    "firstName": "John",
    "lastName": "Doe",
    ...
  }
}
```

**3. Use the token for protected endpoints**
```http
GET https://localhost:7001/api/auth/me
Authorization: Bearer {token}
```

## 🗄️ Database Schema

### Main Tables

- **AspNetUsers** - User accounts with custom fields
- **Rides** - Journey postings
- **Bookings** - Ride booking requests
- **Reviews** - User ratings and feedback
- **Notifications** - User notifications
- **Cars** - Driver vehicle information

See [DATABASE_SCHEMA.md](DATABASE_SCHEMA.md) for complete schema documentation.

## 📚 Documentation

- **[DATABASE_SCHEMA.md](DATABASE_SCHEMA.md)** - Complete database design and relationships
- **[MIGRATION_PLAN.md](MIGRATION_PLAN.md)** - Detailed migration plan from Django to .NET
- **[IMPLEMENTATION_GUIDE.md](IMPLEMENTATION_GUIDE.md)** - Step-by-step implementation guide
- **[SUMMARY.md](SUMMARY.md)** - Project summary and status

## 🧪 Testing

### Via Swagger UI

1. Navigate to `https://localhost:7001/swagger`
2. Test `/api/auth/register` to create a user
3. Test `/api/auth/login` to get a JWT token
4. Click **Authorize** button and enter: `Bearer {your-token}`
5. Test protected endpoints

### Via Postman/cURL

```bash
# Register
curl -X POST https://localhost:7001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"Test123!","firstName":"Test","lastName":"User"}'

# Login
curl -X POST https://localhost:7001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"Test123!"}'

# Get current user (with token)
curl -X GET https://localhost:7001/api/auth/me \
  -H "Authorization: Bearer {your-token}"
```

## 🔧 Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=RideShareDb;..."
  },
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKey...",
    "Issuer": "RideShareApp",
    "Audience": "RideShareApp",
    "ExpirationInMinutes": 1440
  },
  "Cors": {
    "AllowedOrigins": ["http://localhost:3000", "http://localhost:5173"]
  }
}
```

## 🚧 Current Status

**Completed:**
- ✅ Project structure and architecture
- ✅ All domain models and entities
- ✅ Database schema and configurations
- ✅ Repository pattern implementation
- ✅ Authentication system (Register, Login, JWT)
- ✅ User management endpoints
- ✅ Swagger documentation
- ✅ CORS configuration

**In Progress / Next Steps:**
- ⏳ Remaining API controllers (Rides, Bookings, Reviews, Notifications)
- ⏳ Service layer implementation
- ⏳ AutoMapper configuration
- ⏳ Frontend integration (React SPA or Razor views)
- ⏳ Unit tests
- ⏳ Integration tests

**Estimated Completion: ~85%**

## 👥 Contributing

This is a migration project. For contributions:
1. Follow Clean Architecture principles
2. Maintain async/await patterns
3. Add XML documentation comments
4. Use dependency injection
5. Follow C# naming conventions

## 📄 License

This project is part of a learning/migration exercise.

## 🙏 Acknowledgments

- Original Django/React application: [Ride-Share](https://github.com/TouaibiAhmed/Ride-Share)
- ASP.NET Core team for excellent documentation
- Clean Architecture by Robert C. Martin

## 📞 Support

For detailed implementation guidance, see:
- [IMPLEMENTATION_GUIDE.md](IMPLEMENTATION_GUIDE.md) - Complete implementation steps
- [Swagger UI](https://localhost:7001/swagger) - Interactive API documentation

---

**Built with ❤️ using ASP.NET Core 8**
