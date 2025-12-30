# JUI Foundation - .NET MVC

A modern donation website for cancer patients welfare built with ASP.NET Core MVC.

## Features

- 🏠 **Home Page** - Welcome page with donation call-to-action
- ℹ️ **About Us** - Foundation mission, vision, and impact
- 💳 **Donation System** - Dummy payment processing with transaction tracking
- 📞 **Contact Form** - Message submission with validation
- 📱 **Responsive Design** - Modern glassmorphism UI

## Technology Stack

- **Framework**: ASP.NET Core MVC 8.0
- **Database**: Entity Framework Core (In-Memory)
- **Frontend**: HTML5, CSS3, Razor Views
- **Payment**: Dummy payment system (Demo)

## Getting Started

### Prerequisites
- .NET 8.0 SDK

### Running the Application
```bash
dotnet restore
dotnet build
dotnet run
```

Navigate to `https://localhost:5001`

## Project Structure

```
├── Controllers/          # MVC Controllers
├── Models/              # Data Models
├── Views/               # Razor Views
├── Data/                # Entity Framework DbContext
├── wwwroot/             # Static files (CSS, Images)
└── Program.cs           # Application entry point
```

## Features

### Dummy Payment System
- Generates transaction IDs: `TXN{timestamp}{random}`
- Stores donation records in memory
- Shows confirmation with transaction details
- No real payment processing

### Modern UI/UX
- Glassmorphism design with backdrop blur effects
- Gradient backgrounds with image overlays
- Responsive layout for all devices
- Smooth animations and hover effects

## License

© 2023 JUI Foundation. All rights reserved.