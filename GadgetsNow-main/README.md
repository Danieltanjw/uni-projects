# GadgetsNow - E-Commerce Platform

A modern e-commerce web application built with Flask, designed for selling electronic gadgets and technology products. This platform provides a complete online shopping experience with user authentication, product management, and secure transactions.

## Features

- **User Authentication**: Secure registration and login system
- **Product Catalog**: Browse and search electronic gadgets
- **Shopping Cart**: Add/remove items and manage quantities
- **User Profiles**: Manage personal information and order history
- **Admin Panel**: Product and user management capabilities
- **Responsive Design**: Mobile-friendly interface
- **Form Validation**: Client and server-side validation
- **Database Integration**: SQLite database for data persistence

## Technology Stack

- **Backend**: Flask (Python)
- **Database**: SQLite with SQLAlchemy ORM
- **Frontend**: HTML5, CSS3, JavaScript
- **Authentication**: Flask session management
- **Forms**: WTForms for form handling and validation
- **Development**: Flask development server with debug mode

## Prerequisites

- Python 3.7 or higher
- pip package manager
- Virtual environment (recommended)

## Installation & Setup

### 1. Set up Virtual Environment

```bash
# Create virtual environment
python -m venv .venv

# Activate virtual environment
# On Windows:
.venv\Scripts\activate
# On macOS/Linux:
source .venv/bin/activate

# If you encounter execution policy issues on Windows:
# Set-ExecutionPolicy -Scope CurrentUser -ExecutionPolicy Unrestricted
```

### 2. Install Dependencies

```bash
pip install -r requirements.txt
```

### 3. Database Setup

```bash
# Set Flask app
export FLASK_APP=run.py  # On Windows: set FLASK_APP=run.py
# Or use: $env:FLASK_APP = ".\run.py" (PowerShell)

# Initialize database (if needed)
flask shell
>>> from app import sa
>>> sa.create_all()
>>> exit()
```

### 4. Run the Application

```bash
# Development mode (recommended)
flask --debug run

# Or standard mode
flask run
```

The application will be available at `http://localhost:5000`

## Project Structure

```
GadgetsNow-main/
├── app/
│   ├── __init__.py       # Application factory
│   ├── auth.py           # Authentication routes
│   ├── config.py         # Configuration settings
│   ├── forms.py          # WTForms form definitions
│   ├── models.py         # Database models
│   ├── views.py          # Main application routes
│   ├── validators.py     # Custom form validators
│   ├── static/           # CSS, JS, images
│   ├── templates/        # HTML templates
│   └── src/              # Additional source files
├── run.py                # Application entry point
├── requirements.txt      # Python dependencies
├── tests.py              # Unit tests
└── wsgi.py               # WSGI configuration
```

## Key Features Explained

### User Management
- Secure user registration and authentication
- Profile management and order tracking
- Role-based access control

### Product Management
- Dynamic product catalog
- Category-based organization
- Search and filtering capabilities

### Shopping Experience
- Intuitive shopping cart functionality
- Secure checkout process
- Order history and tracking

## Development Features

- **Debug Mode**: Enhanced error reporting and auto-reload
- **Form Validation**: Comprehensive input validation
- **Database Migrations**: Easy schema updates
- **Testing Suite**: Unit tests for core functionality
- **CI/CD Ready**: Jenkinsfile included for deployment

## Configuration

The application uses environment-based configuration. Key settings can be modified in `app/config.py`:

- Database URL
- Secret key for sessions
- Debug mode settings
- Upload configurations

## Testing

```bash
# Run tests
python tests.py
```

## Deployment

The project includes a Jenkinsfile for CI/CD pipeline setup. For production deployment:

1. Set environment variables
2. Configure production database
3. Set up web server (nginx/Apache)
4. Use WSGI server (Gunicorn/uWSGI)

## Contributing

This project was developed as part of university coursework. For contributions:

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is for educational purposes as part of university coursework.

## Troubleshooting

### Common Issues

1. **Virtual Environment Activation Issues**:
   - On Windows, try: `Set-ExecutionPolicy -Scope CurrentUser -ExecutionPolicy Unrestricted`

2. **Database Issues**:
   - Delete `app/db.sqlite3` and run database setup again

3. **Dependency Issues**:
   - Ensure you're using Python 3.7+
   - Try upgrading pip: `python -m pip install --upgrade pip`

4. **Flask App Not Found**:
   - Ensure FLASK_APP environment variable is set correctly
   - Try the alternative PowerShell syntax for Windows

For additional help, refer to the Flask documentation or course materials.