# 🎮 GameStore API

A modern, RESTful API built with .NET 10 for managing an online game store. This API provides comprehensive functionality for managing games, genres, customers, orders, and order items.

## ✨ Features

- **Game Management**: Create, read, update, and delete games with detailed information
- **Genre Management**: Organize games by categories and genres
- **Customer Management**: Handle customer profiles and information
- **Order Management**: Process and manage customer orders
- **Order Items**: Manage items within orders with quantity and pricing
- **Database Integration**: SQL Server with Entity Framework Core for robust data persistence
- **ASP.NET Core Controllers**: RESTful endpoints with proper HTTP semantics

## 🛠️ Technology Stack

| Component | Technology |
|-----------|-----------|
| **Framework** | .NET 10.0 |
| **Web Framework** | ASP.NET Core |
| **ORM** | Entity Framework Core 10.0.9 |
| **Database** | SQL Server |
| **Language** | C# |

## 📋 Project Structure

```
GameStore.Api/
├── Controllers/          # API endpoints
│   ├── GamesController.cs
│   ├── GenreController.cs
│   ├── CustomersController.cs
│   ├── OrdersController.cs
│   └── OrderItemsController.cs
├── Models/
│   └── Entities/        # Database entity models
├── Data/                # Database context and configuration
├── Dtos/                # Data Transfer Objects
├── Program.cs           # Application entry point
├── appsettings.json     # Configuration file
└── GameStore.Api.csproj # Project file
```

## 🚀 Getting Started

### Prerequisites

- .NET 10.0 SDK or later
- SQL Server (2019 or later)
- Visual Studio, VS Code, or Rider (optional but recommended)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/GameStore.git
   cd GameStore
   ```

2. **Update Database Connection String**
   
   Edit `GameStore.Api/appsettings.json` and update the `GameStoreDB` connection string:
   ```json
   "ConnectionStrings": {
     "GameStoreDB": "Data Source=your_server,1433;Initial Catalog=GameStoreDb;User ID=your_user;Password=your_password;Trust Server Certificate=True"
   }
   ```

3. **Restore NuGet Packages**
   ```bash
   dotnet restore
   ```

4. **Apply Database Migrations**
   ```bash
   dotnet ef database update
   ```

5. **Run the Application**
   ```bash
   dotnet run --project GameStore.Api
   ```

The API will be available at `https://localhost:7000` (or the configured port).

## 📚 API Endpoints

### Games
- `GET /api/games` - Get all games
- `GET /api/games/{id}` - Get a specific game
- `POST /api/games` - Create a new game
- `PUT /api/games/{id}` - Update a game
- `DELETE /api/games/{id}` - Delete a game

### Genres
- `GET /api/genres` - Get all genres
- `GET /api/genres/{id}` - Get a specific genre
- `POST /api/genres` - Create a new genre
- `PUT /api/genres/{id}` - Update a genre
- `DELETE /api/genres/{id}` - Delete a genre

### Customers
- `GET /api/customers` - Get all customers
- `GET /api/customers/{id}` - Get a specific customer
- `POST /api/customers` - Create a new customer
- `PUT /api/customers/{id}` - Update a customer
- `DELETE /api/customers/{id}` - Delete a customer

### Orders
- `GET /api/orders` - Get all orders
- `GET /api/orders/{id}` - Get a specific order
- `POST /api/orders` - Create a new order
- `PUT /api/orders/{id}` - Update an order
- `DELETE /api/orders/{id}` - Delete an order

### Order Items
- `GET /api/orderitems` - Get all order items
- `GET /api/orderitems/{id}` - Get a specific order item
- `POST /api/orderitems` - Create a new order item
- `PUT /api/orderitems/{id}` - Update an order item
- `DELETE /api/orderitems/{id}` - Delete an order item

## 🔧 Configuration

### appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "GameStoreDB": "your_connection_string_here"
  }
}
```

### appsettings.Development.json

Used for development-specific settings and logging configuration.

## 📝 Development

### Building the Project
```bash
dotnet build
```

### Running Tests (if applicable)
```bash
dotnet test
```

### Code Format and Style

This project follows C# coding conventions:
- Nullable reference types enabled
- Implicit usings enabled
- PascalCase for class and method names
- camelCase for local variables and parameters

## 🗄️ Database Schema

The database includes the following main entities:
- **Games** - Game information and details
- **Genres** - Game categories
- **Customers** - Customer information
- **Orders** - Customer orders
- **OrderItems** - Items within orders

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 👤 Author

- **Hussein** - Initial development

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📞 Support

For support, email your-email@example.com or open an issue on GitHub.

---

**Made with ❤️ by Hussein**
