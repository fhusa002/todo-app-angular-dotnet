# 📝 Todo App (Angular + .NET)

A simple **Todo List application** demonstrating a modern full-stack architecture using **Angular (frontend)** and **.NET 9 Web API (backend)**.  
This project showcases clean architecture, in-memory data management (no database required), and automated unit testing for reliability.

---

## 🚀 Features
- Add, view, and delete todo items  
- In-memory data store — no external database setup  
- RESTful .NET Web API with Swagger UI  
- Angular 18 frontend with live HTTP integration  
- Unit tests using xUnit + FluentAssertions  

---

## 🧩 Tech Stack
**Frontend:** Angular 18 (TypeScript)  
**Backend:** .NET 9 Web API (C#)  
**Testing:** xUnit + FluentAssertions  
**Architecture:** Layered / Service-based design  

---

## ⚙️ Running the Project

### 1️⃣ Backend (API)
```bash
cd Todo.Api
dotnet restore
dotnet run
```
Runs locally on **http://localhost:5000**  
Swagger UI available at: [http://localhost:5000/swagger](http://localhost:5000/swagger)

---

### 2️⃣ Frontend (Angular)
```bash
cd todo-client
npm install
npm start
```
Runs locally on **http://localhost:4200**

---

### 3️⃣ Run Unit Tests
```bash
cd Todo.Api.Tests
dotnet test
```
✅ All tests should pass — confirming correct add/delete logic.

---

## 🧠 Notes
- All data is stored **in-memory**, so tasks reset when the server restarts.  
- No database configuration required.  
- Built following best practices in code structure, testing, and maintainability.  
- Ensure both the **API** and **Angular client** are running simultaneously for full functionality.

---

## 👤 Author
**Faraaz Husain**  
Melbourne, Australia  
