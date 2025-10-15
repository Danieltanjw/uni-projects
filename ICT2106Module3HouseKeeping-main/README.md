# Hotel Housekeeping Management System (ICT2106 Module 3)

![alt text](https://github.com/yyheng/ICT2106Module3HouseKeeping/blob/main/photo_2021-04-03_00-41-44.jpg "SIT Logo")

A comprehensive hotel housekeeping management system built with ASP.NET Core MVC, designed to streamline housekeeping operations, staff scheduling, and maintenance requests in hotel environments.

## Table of Contents <!-- omit in toc -->
* [Project Description](#project-description)
* [Features](#features)
* [Technology Stack](#technology-stack)
* [Getting Started](#getting-started)
* [System Architecture](#system-architecture)
* [User Roles](#user-roles)
* [Database Setup](#database-setup)
* [Collaborators](#collaborators)

## Project Description

This project was developed during ICT2106 Software Design course, in collaboration with 15 students from 3 different teams. The system demonstrates advanced software design principles and patterns in a real-world hotel management context.

The complete Hotel Management System consists of 3 modules across 9 teams:
- **Module 1**: Front Office Operations
- **Module 2**: Food & Beverage Management  
- **Module 3**: Housekeeping Operations (This Project)

Our team was responsible for Module 3, focusing on comprehensive housekeeping management including room cleaning, maintenance requests, staff scheduling, and inventory management.

## Features

### Core Housekeeping Operations
- **Room Management**: Track room status, cleaning schedules, and occupancy
- **Guest Room Services**: Manage cleaning assignments and service requests
- **Public Area Maintenance**: Schedule and track cleaning of common areas
- **Bar Fridge Management**: Inventory tracking and restocking alerts

### Staff Management
- **Staff Scheduling**: Automated shift assignments and scheduling
- **Role-Based Access**: Different permissions for managers, housemen, and room attendants
- **Performance Tracking**: Monitor staff productivity and task completion

### Request Management
- **Maintenance Requests**: Submit and track repair requests
- **Room Service Requests**: Handle guest service requests
- **Lost & Found**: Manage found items and guest inquiries
- **General Requests**: Handle miscellaneous housekeeping requests

### Administrative Features
- **Notification System**: Real-time alerts for urgent tasks
- **Reporting Dashboard**: Analytics and performance metrics
- **Assignment Management**: Automated task distribution
- **Inventory Management**: Track supplies and equipment

## Technology Stack

- **Framework**: ASP.NET Core MVC
- **Language**: C#
- **Database**: SQL Server with Entity Framework Core
- **Frontend**: HTML5, CSS3, JavaScript, Bootstrap
- **Build Tool**: MSBuild
- **IDE**: Visual Studio Community
- **Package Manager**: NuGet
- **Version Control**: Git

## System Architecture

The application follows the Model-View-Controller (MVC) architectural pattern:

- **Models**: Data entities and business logic
- **Views**: User interface and presentation layer
- **Controllers**: Handle user input and coordinate between models and views
- **Components**: Reusable UI components for specific functionalities
- **ViewModels**: Data transfer objects for complex view scenarios

## User Roles

The system supports multiple user roles with different access levels:

### Manager
- Full system access and administrative privileges
- Staff management and scheduling
- Performance analytics and reporting
- System configuration

### System Administrator
- Technical system management
- User account management
- Database maintenance
- System monitoring

### Room Attendant
- Room cleaning assignments
- Task completion reporting
- Basic request submission
- Personal schedule viewing

### Houseman
- Public area maintenance
- Equipment management
- Inventory tracking
- Maintenance request handling

## Getting Started

### Prerequisites
- Visual Studio Community 2019 or later
- .NET Core 3.1 or later
- SQL Server (LocalDB or full installation)
- Git for version control

### Installation Steps

1. **Clone the Repository**
   ```bash
   git clone [repository-url]
   cd ICT2106Module3HouseKeeping
   ```

2. **Open in Visual Studio**
   - Open `ICT2106Module3.sln` in Visual Studio Community
   - Restore NuGet packages (automatic on build)

3. **Database Setup**
   
   Open Package Manager Console in Visual Studio and run:
   ```powershell
   # Reset database (if needed)
   Drop-Database
   
   # Create new migration
   Add-Migration InitialCreate
   
   # Apply migration to database
   Update-Database
   ```

4. **Seed Initial Data**
   
   Run the following SQL scripts in SQL Server Management Studio or Visual Studio SQL Server Object Explorer:
   - `guestroom.txt` - Guest room data
   - `barfridge.txt` - Bar fridge inventory data
   - `public_area.txt` - Public area information

5. **Run the Application**
   - Press F5 or click "Run" in Visual Studio
   - The application will launch in your default browser

### Login Credentials

The following test accounts are seeded in the database:

**Manager Account**
- Username: `abc`
- Password: `123`

**System Administrator**
- Username: `sysadmin`
- Password: `123`

**Room Attendant**
- Username: `roomattendenttest`
- Password: `123`

### Success Verification

If you see the login page below, the application is running successfully:

![alt text](https://github.com/yyheng/ICT2106Module3HouseKeeping/blob/main/Login.PNG "Login Page")

## Database Setup

Password: 123

<ins>Houseman</ins>

Username: housemantest

Password: 123

## Collaborators
**Team 3** 

1. **Rushiddin** | [@cradlesong-castle](https://github.com/cradlesong-castle)
1. **Lee Yan Xun** | [@Alexthetechkia](https://github.com/Alexthetechkia)
1. **Daniel Tan** | [@1902641](https://github.com/1902641)
1. **Farin** | [@FarinTahrima](https://github.com/FarinTahrima)
1. **Alwin** | [@Auraby](https://github.com/Auraby)

**Team 5** 

1. **Jerone** | [@1902606-JeronePohYongCheng](https://github.com/1902606-JeronePohYongCheng)
1. **Jin Xiang** | [@lemonjin1997](https://github.com/lemonjin1997)
1. **Kelvyn** | [@1902639-OngKelVyn](https://github.com/1902639-OngKelVyn)
1. **Brandon** | [@brandonneo](https://github.com/brandonneo)
1. **Sophie** | [@Fatsophie](https://github.com/Fatsophie)

**Team 8** 

1. **Yeo Yue Heng** | [@yyheng](https://github.com/yyheng)
1. **Gordon** | [@cortenia](https://github.com/cortenia)
1. **Ho Mun** | [@1902660-Loke-Ho-Mun](https://github.com/1902660-Loke-Ho-Mun)
1. **Derrick Toh Zhi Hong** | [@Derricktoh51](https://github.com/Derricktoh51)
1. **Irvyn** | [@Cerisez](https://github.com/Cerisez)
