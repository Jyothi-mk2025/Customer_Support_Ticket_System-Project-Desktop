
# Customer Support Ticket System

## Overview
This project is a Customer Support Ticket System built using:
- C# WinForms (Frontend)
- ASP.NET Web API (Backend)
- MySQL (Database)

The system allows users to create and manage support tickets, while admins can assign, update status, and track ticket history.

---

## Tech Stack
- Frontend: WinForms (.NET)
- Backend: ASP.NET Core Web API
- Database: MySQL
- Data Access: Dapper
- Communication: JSON over HTTP

---

## User Roles

### User
- Create ticket
- View own tickets
- Add comments

### Admin
- View all tickets
- Assign tickets
- Update status
- Add comments
- View history

---

## Features
- Ticket creation with auto-generated ticket number
- Role-based ticket access
- Ticket assignment
- Status workflow (Open → In Progress → Closed)
- Comment system
- Ticket status history tracking
- Business rule validations
- Exception handling with proper responses

---

## Database Tables
- Users
- Tickets
- TicketComments
- TicketStatusHistory

---

## How to Run

1. Clone repository
2. Run MySQL script
3. Update connection string in appsettings.json
4. Run API project
5. Run WinForms project

---

## Key Highlights
- Clean architecture with API separation
- Dapper for optimized queries
- Role-based UI rendering
- Business rule enforcement
- Real-time data updates

---

## Demo
(Add your screen recording link here)

---