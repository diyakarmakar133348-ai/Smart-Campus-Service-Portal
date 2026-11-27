# 🎓 Smart Campus Service Portal

A web-based campus service management application developed using C#, ASP.NET Core, Entity Framework Core and SQLite.

## 🎯 Aim
Develop Smart Campus Service Portal – Feature Extension (Integrate MVC + Database + API).

## ✨ Features

- 🏠 Interactive Dashboard
- 📝 Submit Campus Service Requests
- 📋 View All Service Requests
- 🔄 Update Request Status
- 🗑️ Delete Service Requests
- 🗄️ SQLite Database Integration
- 🔌 REST API Integration
- 📊 JSON Data Display
- 🌱 Automatic Sample Data Insertion

## 🛠️ Technologies Used

- C#
- ASP.NET Core
- .NET 8
- Entity Framework Core
- SQLite
- REST API
- HTML
- CSS
- Visual Studio Code

## 📂 Project Structure

```text
SmartCampusServicePortal/
│
├── Program.cs
├── SmartCampusServicePortal.csproj
├── appsettings.json
├── README.md
└── .gitignore
```

## 🚀 How to Run

**1. Clone the repository**

```bash
git clone https://github.com/diyakarmakar133348-ai/Smart-Campus-Service-Portal.git
```

**2. Open the project folder**

```bash
cd Smart-Campus-Service-Portal
```

**3. Restore packages**

```bash
dotnet restore
```

**4. Build the project**

```bash
dotnet build
```

**5. Run the application**

```bash
dotnet run
```

Open the localhost URL displayed in the terminal.

## 🔗 Application Routes

| Feature | Route |
|---|---|
| Dashboard | `/` |
| Service Requests | `/Requests` |
| Create Request | `/Requests/Create` |
| REST API | `/api/requests` |

## 🔌 API Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/requests` | Get all requests |
| GET | `/api/requests/{id}` | Get request by ID |
| POST | `/api/requests` | Create a new request |

## 🗄️ Database

The application uses SQLite with Entity Framework Core. The database is created automatically when the application runs.

## 📚 Learning Outcomes

- Understanding ASP.NET Core MVC.
- Implementing CRUD operations.
- Database connectivity using SQLite.
- Entity Framework Core integration.
- REST API development.
- Working with JSON responses.

## 👩‍💻 Developed By

**Diya Karmakar**

⭐ Thank you for visiting my project!

**All Rights Reserved by Diya** © 2026
