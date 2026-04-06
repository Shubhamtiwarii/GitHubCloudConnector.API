GitHub Cloud Connector (ASP.NET Core)

📌 Overview

This project is a GitHub Cloud Connector built using ASP.NET Core Web API following Clean Architecture principles.

It integrates with GitHub REST APIs to:

* Fetch repositories
* Create issues
* List issues

🧱 Architecture

The project follows Clean Architecture:

* **API Layer** → Controllers (Presentation)
* **Application Layer** → Business Logic, DTOs, Interfaces
* **Infrastructure Layer** → GitHub API integration
* **Domain Layer** → Core entities

🔐 Authentication

* Implemented using **GitHub Personal Access Token (PAT)**
* Token is stored securely in `appsettings.json`
* Passed via Authorization Header

 ⚙️ Setup Instructions

### 1. Clone Repository

```bash
git clone https://github.com/your-username/GitHubConnector.git
cd GitHubConnector
```

---

### 2. Configure Token

Open:

```
appsettings.json
```

Update:

```json
"GitHubSettings": {
  "Token": "your_github_token_here",
  "BaseUrl": "https://api.github.com/"
}
```

---

### 3. Run Project

Open solution in Visual Studio and click:

▶️ Run (F5)

Swagger will open automatically.

---

## 🌐 API Endpoints

### 🔹 Get Repositories

```
GET /api/github/repos/{username}
```

---

### 🔹 Create Issue

```
POST /api/github/create-issue?owner={owner}&repo={repo}
```

Body:

```json
{
  "title": "Test Issue",
  "body": "Created via API"
}
```

---

### 🔹 List Issues

```
GET /api/github/list-issues?owner={owner}&repo={repo}
```

---

## 🧪 Example

```bash
GET /api/github/repos/octocat
```

---

## ⚠️ Error Handling

* API responses validated
* Exceptions handled with proper status codes

---

## 🛠 Tech Stack

* ASP.NET Core Web API
* C#
* HttpClient
* Newtonsoft.Json

---

## 🎯 Features Implemented

✔ Authentication using PAT
✔ Fetch repositories
✔ Create issue
✔ List issues
✔ Clean architecture
✔ Error handling

## 👨‍💻 Author

Shubham Tiwari
