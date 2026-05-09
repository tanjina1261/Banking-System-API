# 🏦 Banking System API

A simple banking system REST API built using ASP.NET Core Web API.  
This project demonstrates basic backend development concepts including REST APIs, routing, controllers, and in-memory data storage.

---

## ✨ Features

- Create bank accounts
- View all accounts
- Deposit money
- Withdraw money
- Transfer money between accounts
- RESTful API endpoints
- Swagger API documentation

---

## 🛠️ Technologies Used

- ASP.NET Core Web API
- C#
- Swagger / OpenAPI

---

### Swagger UI

---

## 🚀 How to Run

1. Clone the repository

```bash
git clone https://github.com/tanjina1261/Banking-System-API.git
```

2. Open the project folder

```bash
cd Banking-System-API
```

3. Run the project

```bash
dotnet run
```

4. Open Swagger in browser

```plaintext
http://localhost:5201/swagger
```

---

## 📂 Project Structure

```plaintext
Banking-System-API/
│
├── Controllers/
├── Models/
├── Properties/
├── Program.cs
├── appsettings.json
├── BankingApi.csproj
├── README.md
└── screenshots/
    └── swagger.png
```

---

## 📌 API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/account` | Get all accounts |
| POST | `/api/account` | Create account |
| POST | `/api/account/deposit` | Deposit money |
| POST | `/api/account/withdraw` | Withdraw money |
| POST | `/api/account/transfer` | Transfer money |

---

## 🎯 Future Improvements

- Database integration with SQL Server
- JWT Authentication
- User login system
- Transaction history
- Account balance validation
- Frontend integration

---

## 👩‍💻 Developer

Developed by Tanjina Faria.