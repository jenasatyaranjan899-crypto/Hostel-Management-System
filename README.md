# Hostel Management System

A hostel management web application built with **ASP.NET Web Forms, C#, ADO.NET and SQL Server**, deployed live with an MSSQL database.

**Live demo:** http://satya-hostel.tryasp.net/Login.aspx

## Features

- Admin and Student login with session protection
- Student registration with duplicate-email validation
- Room management with capacity check during allotment
- Student add, search, edit and delete
- Fee payment add, edit and delete with Paid/Pending status
- Admin dashboard: total students, rooms, fees collected and pending fees
- Student dashboard: room number, monthly fee, fee status and join date

## Tech Stack

- ASP.NET Web Forms (.NET Framework 4.7.2)
- C#
- ADO.NET
- SQL Server (MSSQL)
- HTML, CSS
- MonsterASP.NET hosting

## Database Tables

- `Admin` - admin login
- `Rooms` - room number, capacity, monthly fee
- `Students` - student details and room allotment
- `Payments` - fee payments and status

## Run Locally

1. Create the `HostelDB` database and tables in SQL Server.
2. In `Web.config`, set the `HostelCon` connection string to your local SQL Server.
3. Open the solution in Visual Studio and run `Login.aspx`.

> Do not commit a real database password to GitHub. Keep the password in your local/hosting `Web.config` only.

## Author

**Satya Ranjan Jena**
- GitHub: https://github.com/jenasatyaranjan899-crypto
- LinkedIn: https://www.linkedin.com/in/satya-ranjan-j1
- Portfolio: https://jenasatyaranjan899-crypto.github.io/satya-portfolio/
