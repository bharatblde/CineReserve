# 🎬 CineReserve – Real-Time Movie Ticket & Seat Booking Platform

## 📌 Project Overview

CineReserve is a full-stack real-time movie ticket booking application developed using:

* Angular (Frontend)
* .NET 10 Web API (Backend)
* MS SQL Server (Database)

The application allows users to:

* Register and Login securely using JWT Authentication
* View interactive theatre seat layouts
* Select seats dynamically
* View real-time ticket pricing
* Book seats securely
* Prevent duplicate seat bookings using concurrency control
* Load sold seats dynamically from database

---

# 🚀 Features Implemented

## 🔐 Authentication Module

### User Registration

* Users can create new accounts
* Passwords are encrypted using BCrypt hashing
* Initial mock credit balance supported

### User Login

* JWT Token based authentication
* Token stored in localStorage
* Protected booking APIs

### Logout

* Removes JWT token
* Returns user back to login page

---

# 🎟️ Seat Booking System

## Interactive Seat Matrix

Dynamic theatre seat layout built using Angular.

### Seat States

| State     | Color |
| --------- | ----- |
| Available | Green |
| Selected  | Blue  |
| Sold      | Grey  |

### Functionalities

* Real-time seat selection
* Multiple seat selection
* Dynamic booking summary
* Dynamic pricing calculation
* VIP row pricing support

---

# ⚡ Real-Time Sold Seats

Sold seats are loaded dynamically from SQL Server.

After booking:

* Seats become unavailable instantly
* Grey seats remain after page refresh
* Backend and frontend stay synchronized

---

# 🔥 Concurrency Control

One of the most important features implemented.

If two users try booking the same seat simultaneously:

* Backend transaction control ensures consistency
* SQL unique constraints prevent duplicate booking
* Only first booking succeeds
* Second request receives:

```text
Seat Already Booked
```

---

# 🛠️ Technology Stack

| Layer               | Technology            |
| ------------------- | --------------------- |
| Frontend            | Angular               |
| Backend             | .NET 10 Web API       |
| Database            | SQL Server            |
| ORM                 | Entity Framework Core |
| Authentication      | JWT                   |
| Styling             | Bootstrap + CSS       |
| Password Encryption | BCrypt                |

---

# 📂 Project Structure

```text
CineReserve
│
├── backend
│   └── CineReserve.API
│
├── frontend
│   └── cine-reserve-ui
│
└── database
```

---

# 🧩 Frontend Architecture (Angular)

## Components

### Login Component

Handles:

* Login
* Registration
* JWT storage
* Authentication UI

### Seat Layout Component

Handles:

* Seat rendering
* Seat selection
* Booking summary
* Price calculation
* Booking API integration

---

# 🎨 Frontend Features

## Dynamic Seat Rendering

Implemented using Angular structural directives:

```html
*ngFor
```

## Conditional Styling

Implemented using:

```html
[ngClass]
```

## Real-Time UI Updates

Seat states update instantly after successful booking.

---

# ⚙️ Backend Architecture (.NET 10)

## REST APIs

### Authentication APIs

| Endpoint           | Method |
| ------------------ | ------ |
| /api/auth/register | POST   |
| /api/auth/login    | POST   |

### Booking APIs

| Endpoint                | Method |
| ----------------------- | ------ |
| /api/bookings           | POST   |
| /api/seats/{showtimeId} | GET    |

---

# 🔐 JWT Authentication

JWT tokens are generated after successful login.

Frontend stores token in:

```text
localStorage
```

Protected APIs require:

```text
Authorization: Bearer <token>
```

---

# 💾 Database Design

## Tables Used

| Table         | Purpose                 |
| ------------- | ----------------------- |
| Users         | User information        |
| Movies        | Movie details           |
| Showtimes     | Movie timing details    |
| Bookings      | Booking records         |
| TicketDetails | Individual booked seats |

---

# 🔒 Database-Level Concurrency Protection

Implemented using composite unique constraints.

Configured inside:

```csharp
OnModelCreating()
```

```csharp
modelBuilder.Entity<TicketDetail>()
    .HasIndex(t => new
    {
        t.ShowtimeId,
        t.RowNumber,
        t.SeatNumber
    })
    .IsUnique();
```

This guarantees:

✅ Same seat cannot be booked twice

---

# 🔄 Transaction Management

Booking operations are wrapped inside EF Core database transactions.

If any seat booking fails:

* Entire transaction rolls back
* Database consistency maintained

---

# 💡 Dynamic Pricing Logic

VIP rows use premium pricing.

Example:

| Rows | Price |
| ---- | ----- |
| A-E  | ₹200  |
| F-H  | ₹300  |

---

# 🧠 Important Angular Concepts Used

* Standalone Components
* Component-Based Architecture
* Data Binding
* Event Binding
* Structural Directives
* Conditional Rendering
* Angular Services
* HTTP Client
* Dynamic CSS Classes

---

# 🧠 Important Backend Concepts Used

* REST APIs
* JWT Authentication
* Entity Framework Core
* DTOs
* Transactions
* Middleware
* SQL Constraints
* Concurrency Handling

---

# 🎬 Demo Flow

## 1. User Login

* User enters credentials
* JWT token generated

## 2. Interactive Seat Selection

* Available seats shown in green
* Selected seats shown in blue

## 3. Dynamic Pricing

* Booking summary updates automatically

## 4. Confirm Booking

* Booking stored in SQL Server
* Seats become grey

## 5. Duplicate Booking Prevention

* Attempting same seat again shows:

```text
Seat Already Booked
```

---

# 📷 UI Features

* Professional Login/Register Page
* Gradient Background
* Responsive Layout
* Booking Summary Panel
* Cinema Screen Layout
* Interactive Seat Grid
* Modern Bootstrap Styling

---

# 📈 Future Enhancements

* Admin Dashboard
* Multiple Movies
* Showtime Tabs
* Online Payment Gateway
* Email Ticket Generation
* QR Code Tickets
* Live Notifications

---

# 🏆 Key Learning Outcomes

This project helped in understanding:

* Full-stack development
* Frontend-backend integration
* JWT authentication
* Real-time UI updates
* Database transactions
* Concurrency control
* REST API development
* Angular component architecture

---

# 👨‍💻 Developed By

Bharat 

---

# 📌 Conclusion

CineReserve demonstrates a real-world scalable movie booking workflow with secure authentication, real-time seat handling, transactional integrity, and professional full-stack architecture.
