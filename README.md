# 📝 TodoApp — ASP.NET Core Minimal API + Vanilla JS Frontend

A simple **full-stack Todo application** built with **ASP.NET Core Minimal APIs** for the backend and a static **HTML + JavaScript frontend**.

This project demonstrates the basics of ASP.NET Core (routing, JSON APIs, serving static files) and frontend integration using Fetch API.

---

## 🚀 Features

* ✅ Add new tasks
* ✅ View all tasks
* ✅ Toggle completion status
* ✅ Delete tasks
* ✅ Simple Bootstrap-styled UI
* ✅ REST API built with ASP.NET Core Minimal API

---

## 📂 Project Structure

```
TodoApp/
  Program.cs           # ASP.NET Core minimal API definitions
  TodoApp.csproj       # Project file
  Models/
    TodoItem.cs        # Todo model
  wwwroot/
    index.html         # Frontend (HTML + JS + Bootstrap)
```

---

## ⚡ Tech Stack

* **Backend:** ASP.NET Core 7 (Minimal API), C#
* **Frontend:** HTML, JavaScript (Fetch API), Bootstrap 5
* **Data Storage:** In-memory `List<TodoItem>` (non-persistent)

---

## ▶️ Getting Started

### Prerequisites

* [.NET SDK 7 or later](https://dotnet.microsoft.com/en-us/download)
* VS Code or any C# IDE

### Steps

1. Clone this repo:

   ```bash
   git clone https://github.com/<your-username>/TodoApp.git
   cd TodoApp
   ```
2. Run the project:

   ```bash
   dotnet run
   ```
3. Open the app in your browser:
   [http://localhost:5106](http://localhost:5106) (port may vary)

---

## 📡 API Endpoints

| Method | Endpoint                 | Description              |
| ------ | ------------------------ | ------------------------ |
| GET    | `/api/todos`             | Get all todos            |
| POST   | `/api/todos`             | Add a new todo           |
| PUT    | `/api/todos/{id}/toggle` | Toggle completion status |
| DELETE | `/api/todos/{id}`        | Delete a todo            |

Example JSON for `POST /api/todos`:

```json
{
  "title": "Learn ASP.NET",
  "isDone": false
}
```

---

## 🎨 Screenshots

### UI

![Todo UI](./home/ken/Pictures/Screenshot.png)
(Add your screenshot here after running the app)

---

## 🛠️ Future Improvements

* 🔗 Add persistent storage with **Entity Framework Core + SQLite**
* 👤 User authentication (login/register)
* 🌐 Deploy to **Azure App Service**

---

## 📄 License

This project is open-source and available under the [MIT License](LICENSE).
