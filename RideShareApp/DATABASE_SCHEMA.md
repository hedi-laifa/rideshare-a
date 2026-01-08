# 🗄️ Database Schema Design

## Entity Relationship Diagram

```
Users (1) ──────< (N) Rides (Driver)
Users (1) ──────< (N) Bookings (Passenger)
Rides (1) ──────< (N) Bookings
Users (1) ──────< (N) Reviews (Reviewer)
Users (1) ──────< (N) Reviews (Reviewee)
Rides (1) ──────< (N) Reviews
Users (1) ────── (1) Car
Users (1) ──────< (N) Notifications (Recipient)
Users (1) ──────< (N) Notifications (Sender)
```

---

## Tables

### **1. AspNetUsers** (Identity)
Extended with custom fields:

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| Id | string | PK | User ID (GUID) |
| Email | string(256) | UNIQUE, NOT NULL | Email address |
| UserName | string(256) | UNIQUE, NOT NULL | Username |
| PasswordHash | string | NOT NULL | Hashed password |
| FirstName | string(100) | NOT NULL | First name |
| LastName | string(100) | NOT NULL | Last name |
| Avatar | string(500) | NULL | Avatar image URL/path |
| Bio | string(500) | NULL | User biography |
| PhoneNumber | string(20) | NULL | Phone number |
| Location | string(255) | NULL | User location |
| IsVerified | bit | DEFAULT 0 | Email verification status |
| RidesGiven | int | DEFAULT 0 | Total rides as driver |
| RidesTaken | int | DEFAULT 0 | Total rides as passenger |
| TotalDistance | decimal(18,2) | DEFAULT 0 | Total distance in km |
| CreatedAt | datetime2 | DEFAULT GETUTCDATE() | Registration date |
| UpdatedAt | datetime2 | NULL | Last update |

---

### **2. Cars**

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| Id | int | PK, IDENTITY | Car ID |
| UserId | string | FK(Users.Id), UNIQUE | Owner user ID |
| Make | string(100) | NOT NULL | Car manufacturer |
| Model | string(100) | NOT NULL | Car model |
| Color | string(50) | NULL | Car color |
| Year | int | NULL | Manufacturing year |
| LicensePlate | string(20) | NULL | License plate number |
| CarImage | string(500) | NULL | Car image URL/path |
| CreatedAt | datetime2 | DEFAULT GETUTCDATE() | Record creation |
| UpdatedAt | datetime2 | NULL | Last update |

---

### **3. Rides**

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| Id | int | PK, IDENTITY | Ride ID |
| DriverId | string | FK(Users.Id), NOT NULL | Driver user ID |
| Origin | string(255) | NOT NULL | Starting location |
| OriginAddress | string(500) | NULL | Full origin address |
| Destination | string(255) | NOT NULL | Destination location |
| DestinationAddress | string(500) | NULL | Full destination address |
| DepartureTime | datetime2 | NOT NULL | Departure date/time |
| ArrivalTime | datetime2 | NULL | Expected arrival time |
| Price | decimal(10,2) | NOT NULL | Price per seat |
| SeatsAvailable | int | NOT NULL | Available seats |
| TotalSeats | int | NOT NULL | Total seats |
| Description | string(1000) | NULL | Ride description |
| Status | string(20) | NOT NULL | upcoming/in_progress/completed/cancelled |
| InstantBooking | bit | DEFAULT 0 | Auto-accept bookings |
| SmokingAllowed | bit | DEFAULT 0 | Smoking preference |
| PetsAllowed | bit | DEFAULT 0 | Pets allowed |
| LuggageAllowed | bit | DEFAULT 1 | Luggage allowed |
| CreatedAt | datetime2 | DEFAULT GETUTCDATE() | Ride creation |
| UpdatedAt | datetime2 | NULL | Last update |

**Indexes:**
- `IX_Rides_Origin_Destination` (Origin, Destination)
- `IX_Rides_DepartureTime` (DepartureTime)
- `IX_Rides_Status` (Status)
- `IX_Rides_DriverId` (DriverId)

---

### **4. Bookings**

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| Id | int | PK, IDENTITY | Booking ID |
| RideId | int | FK(Rides.Id), NOT NULL | Ride reference |
| PassengerId | string | FK(Users.Id), NOT NULL | Passenger user ID |
| Seats | int | NOT NULL, DEFAULT 1 | Number of seats booked |
| Status | string(20) | NOT NULL | pending/accepted/declined/cancelled |
| Message | string(1000) | NULL | Message to driver |
| CreatedAt | datetime2 | DEFAULT GETUTCDATE() | Booking creation |
| UpdatedAt | datetime2 | NULL | Last update |

**Constraints:**
- UNIQUE (RideId, PassengerId) - One booking per user per ride

**Indexes:**
- `IX_Bookings_Status` (Status)
- `IX_Bookings_RideId_Status` (RideId, Status)
- `IX_Bookings_PassengerId` (PassengerId)

---

### **5. Reviews**

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| Id | int | PK, IDENTITY | Review ID |
| RideId | int | FK(Rides.Id), NOT NULL | Related ride |
| ReviewerId | string | FK(Users.Id), NOT NULL | User giving review |
| RevieweeId | string | FK(Users.Id), NOT NULL | User being reviewed |
| Rating | int | NOT NULL, CHECK (1-5) | Rating 1-5 stars |
| Comment | string(1000) | NULL | Review comment |
| CreatedAt | datetime2 | DEFAULT GETUTCDATE() | Review creation |
| UpdatedAt | datetime2 | NULL | Last update |

**Constraints:**
- UNIQUE (RideId, ReviewerId, RevieweeId)
- CHECK (ReviewerId != RevieweeId)

**Indexes:**
- `IX_Reviews_RevieweeId_Rating` (RevieweeId, Rating)

---

### **6. Notifications**

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| Id | int | PK, IDENTITY | Notification ID |
| RecipientId | string | FK(Users.Id), NOT NULL | Recipient user ID |
| SenderId | string | FK(Users.Id), NULL | Sender user ID |
| NotificationType | string(30) | NOT NULL | Type of notification |
| Title | string(255) | NOT NULL | Notification title |
| Message | string(1000) | NOT NULL | Notification message |
| RideId | int | FK(Rides.Id), NULL | Related ride |
| BookingId | int | FK(Bookings.Id), NULL | Related booking |
| IsRead | bit | DEFAULT 0 | Read status |
| ReadAt | datetime2 | NULL | Read timestamp |
| CreatedAt | datetime2 | DEFAULT GETUTCDATE() | Notification creation |

**Notification Types:**
- ride_request
- request_accepted
- request_declined
- ride_cancelled
- booking_cancelled
- new_review

**Indexes:**
- `IX_Notifications_RecipientId_IsRead` (RecipientId, IsRead)
- `IX_Notifications_Type` (NotificationType)
- `IX_Notifications_CreatedAt` (CreatedAt DESC)

---

## Computed Fields / Properties

### User Properties (Calculated)
- **FullName**: FirstName + " " + LastName
- **Rating**: AVG(Reviews.Rating) WHERE RevieweeId = UserId
- **ReviewsCount**: COUNT(Reviews) WHERE RevieweeId = UserId
- **TotalEarnings**: SUM(Bookings.Seats * Ride.Price) WHERE Ride.DriverId = UserId AND Booking.Status = 'accepted'

### Ride Properties (Calculated)
- **SeatsBooked**: TotalSeats - SeatsAvailable
- **IsFull**: SeatsAvailable == 0

---

## Sample Queries

### Get Available Rides
```sql
SELECT * FROM Rides
WHERE Status = 'upcoming'
  AND SeatsAvailable > 0
  AND DepartureTime > GETUTCDATE()
  AND Origin LIKE '%{origin}%'
  AND Destination LIKE '%{destination}%'
ORDER BY DepartureTime ASC
```

### Get User's Average Rating
```sql
SELECT AVG(CAST(Rating AS FLOAT)) as AverageRating
FROM Reviews
WHERE RevieweeId = @UserId
```

### Get Pending Bookings for Driver
```sql
SELECT b.*, u.FirstName, u.LastName, u.Avatar
FROM Bookings b
INNER JOIN Rides r ON b.RideId = r.Id
INNER JOIN AspNetUsers u ON b.PassengerId = u.Id
WHERE r.DriverId = @UserId
  AND b.Status = 'pending'
ORDER BY b.CreatedAt DESC
```

---

## Migration Strategy

1. **Initial Migration**: Create all tables with Identity framework
2. **Seed Data**: Add sample users, rides, and bookings for testing
3. **Indexes**: Create performance indexes
4. **Stored Procedures** (Optional): Complex queries for reporting

---

## Notes

- All datetime fields use **UTC** timezone
- Money values use **decimal(10,2)** for precision
- Status enums stored as **strings** for readability
- Soft delete can be added with `IsDeleted` flag if needed
- Audit fields (CreatedAt, UpdatedAt) on all tables
