# Examination – Entity Framework

Database driven booking system built with Entity Framework Core and PostgreSQL.

---

## Introduction

In this examination I have created a booking system using
Entity Framework Core with PostgreSQL.

The purpose of the application is to demonstrate how Entity Framework
is used to model data, handle relationships and perform CRUD operations.

The application is implemented as a console application.

---

## Domain description

The system represents a basic booking domain:

- Customers
- Rooms
- Bookings

A customer can book a room for a specific time period.

---

## Data model

The application consists of three main entities:

- `Customer`
- `Room`
- `Booking`

### Relationships

- **1–N**  
  A customer can have multiple bookings  
  A room can have multiple bookings  

- **M–M**  
  Customers and rooms are connected through the `Booking` entity

The data model is created using Code First.

---

## Constraints

To ensure data quality the following constraints are used:

- `Required`
- `MaxLength`
- Unique indexes (for example email and room name)

---

## Migrations

The project uses Entity Framework Core Code First with migrations.

At least one migration is created and applied to generate the database schema.

---

## Seed data

Seed data is added when the application runs to make testing possible.

The seed includes:

- Customers
- Rooms

Bookings are seeded dynamically in the application if no one exist, and overlapping bookings are prevented.

---

## CRUD operations

The application demonstrates full CRUD functionality:

- Create data (customers, rooms and bookings)
- Read data using `Include()` to load related entities
- Update existing bookings
- Delete bookings (Bookings are removed with `Remove()` in Program.cs   and changes are saved with `SaveChanges()`)

---

## Handling relationships

Bookings connect customers and rooms.

Before a booking is created, the application checks for overlapping
booking dates to prevent double bookings for the same room.

---

## Installation and setup

```markdown
### Start PostgreSQL

```powershell
docker run -d --name booking-postgres -e POSTGRES_USER=bookinguser -e POSTGRES_PASSWORD=bookingpass -e POSTGRES_DB=bookingdb -p 5432:5432 postgres:16

### Run the application

```powershell
dotnet run


---