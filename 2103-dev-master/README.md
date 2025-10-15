# Hotel Booking Management System (2103-Dev)

A comprehensive hotel booking and management system built with Flask, supporting both SQL (MySQL) and NoSQL (MongoDB) database implementations. This system provides a complete solution for hotel reservations, user management, and payment processing.

## Features

- **Dual Database Support**: Choose between MySQL and MongoDB implementations
- **User Authentication**: Secure login and registration system with password hashing
- **Hotel Management**: Browse hotels, view ratings, and manage hotel listings
- **Booking System**: Complete reservation management with cart functionality
- **Payment Processing**: Integrated payment system for bookings
- **Session Management**: Secure user sessions with automatic timeout
- **Responsive Design**: Modern web interface with Bootstrap styling

## Technology Stack

- **Backend**: Flask (Python)
- **Databases**: MySQL / MongoDB
- **Authentication**: Flask-Bcrypt for password hashing
- **Frontend**: HTML5, CSS3, JavaScript, Bootstrap
- **Session Management**: Flask sessions with security

## Prerequisites

- Python 3.7 or higher
- MySQL Server (for SQL version) or MongoDB Atlas account (for NoSQL version)
- pip package manager

## Installation

### For SQL Version (MySQL)

```bash
# Install required packages
pip install flask
pip install flask_mysqldb
pip install flask_bcrypt

# For Windows users, you might need to install mysqlclient first:
pip install mysqlclient-1.4.6-cp37-cp37m-win32
```

### For NoSQL Version (MongoDB)

```bash
# Install required packages
pip install flask
pip install Flask-PyMongo
pip install pymongo[srv]
pip install dnspython
pip install flask_bcrypt
```

## Configuration

1. **Database Setup**:
   - For MySQL: Update database credentials in `sql.py`
   - For MongoDB: Update connection string in `nosql.py`

2. **Environment Setup**:
   - Ensure you're using Python 3.7 for optimal compatibility
   - Set up your database schema using the provided migration scripts

## Running the Application

### SQL Version
```bash
python sql.py
```

### NoSQL Version
```bash
python nosql.py
```

The application will start on `http://localhost:5000`

## Project Structure

```
2103-dev-master/
├── sql.py                 # Main application file (MySQL version)
├── nosql.py              # Main application file (MongoDB version)
├── src_mySQL/            # MySQL-specific modules
│   ├── login.py          # Authentication logic
│   ├── hotel.py          # Hotel management
│   ├── bookingManagement.py  # Booking operations
│   └── processpayment.py # Payment processing
├── src_noSQL/            # MongoDB-specific modules
├── templates/            # HTML templates
├── static/               # CSS, JS, and image assets
└── Migration Script/     # Database migration utilities
```

## Key Features Explained

- **Multi-Database Architecture**: Seamlessly switch between SQL and NoSQL implementations
- **Secure Authentication**: Password hashing and session management
- **Shopping Cart**: Add multiple hotel bookings before checkout
- **Rating System**: Display top-rated hotels on the homepage
- **Responsive Design**: Mobile-friendly interface

## Contributing

This project was developed as part of ICT2103 coursework. For contributions or issues, please follow standard Git workflow practices.

## License

This project is for educational purposes as part of university coursework.
