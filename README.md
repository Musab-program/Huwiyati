# 🏛️ Huwiyati (هويتي) - Digital Identity & Civil Services Platform

[![.NET 9.0](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture-blue.svg)](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures#clean-architecture)
[![Entity Framework Core](https://img.shields.io/badge/EF%20Core-9.0-purple.svg)](https://learn.microsoft.com/en-us/ef/core/)
[![License](https://img.shields.io/badge/License-Proprietary-red.svg)](#license)

**Huwiyati (هويتي)** is a sovereign national digital identity and unified civil registry platform engineered with **.NET 9** following the principles of **Clean Architecture**, **Domain-Driven Design (DDD)**, and enterprise-grade security standards.

The platform provides digitized identity management, multi-role governance (Citizens, Staff, Branch Admins, and SuperAdmins), physical card issuance (National ID, Family Card, Passport, Birth/Death Certificates), citizen service requests, QR document verification, and an AI-powered citizen assistant chatbot.

---

## 🌟 Key Capabilities & Features

### 1. 🔐 Identity & Authentication (Zero-Trust Security)
- **National Number Sovereign Identity**: Accounts strictly tethered to civil registry records (`Person`) and limited to `PendingActivation` updates during unverified registration retries.
- **Onboarding & Login Device Trust**: Mandatory `DeviceIdentifier` registration during sign-up (`Register`) as untrusted, trusted automatically upon registration OTP confirmation (`VerifyOTP`), plus automatic OTP challenges for unrecognized login devices and self-service device revocation.
- **Role-Based Access Control (RBAC)**: Case-insensitive requested role matching on login with canonical role claims (`Citizen`, `Employee`, `Admin`, `SuperAdmin`) and `Email` included in `LoginResultDto`.
- **Stateless Two-Factor Email/Phone & Password Lifecycle**:
  - Password recovery and reset flow (`forgot-password`, `verify-reset-code`, `reset-password`).
  - Dual-phase self-service email/phone updates (`request` & `confirm`), account deactivation/reactivation, and dual-step `SuperAdmin` role transfer.

### 2. 🤖 AI Citizen Assistant Chatbot (`api/v1/chatbot`)
- **Single Continuous Conversation**: Each citizen has a persistent conversation history (`ChatConversation` & `ChatMessage`) with paginated retrieval.
- **Hybrid Arabic RAG (`KnowledgeRetriever`)**: Backed by Markdown knowledge-base documents (`Huwiyati.Infrastructure/Chatbot/KnowledgeBase/`), Arabic text normalization, optional semantic embeddings, and live cached active service branch lookups.
- **Gemini AI Integration (`GeminiAiModelClient`)**: Conversational query rewriting and grounded answers via Google Gemini REST API (`ChatbotSettings`).

### 3. 🗂️ Civil Registry, Documents & Service Requests
- **National Identification Card**: Issue, renew, and update citizen details with biometric photo/document uploads.
- **Family Status Record (Family Card)**: Family creation, renewals, adding wives, and member status updates.
- **Digital Passport & Travel Records**: Passport issuance/renewal and border entry/exit logging.
- **Vital Statistics (Birth & Death)**: Digital birth certificate provisioning and automated deceased status propagation across records.
- **QR Verification & Citizen Portal**: Public verification (`api/v1/verification/{payload}`), citizen self-service documents/family/profile views, citizen & employee service requests, and in-app notifications.

### 4. 🏢 Sovereign Organization & Branch Hierarchy
- **Branch-Level Governance**: Organizations, branch CRUD with soft delete/restore, branch admins, and employees management.
- **Service Center Lookup**: Public discovery of active ministries, authorities, and regional service centers (`api/v1/service-centers-lookup`).

---

## 🏗️ Architecture & Project Structure

Huwiyati adheres strictly to the four-layer **Clean Architecture**:

```
Huwiyati/
├── 📁 Huwiyati.Domain            # Enterprise Core (Entities, Enums, Value Objects, Domain Events)
├── 📁 Huwiyati.Application       # Business Logic (Use Cases, Handlers, DTOs, Validators)
├── 📁 Huwiyati.Infrastructure    # External Concerns (EF Core, SQL Server, Identity, Email, Gemini AI & RAG)
├── 📁 Huwiyati.API               # Presentation Layer (Controllers, Middlewares, Filters, Swagger/OpenAPI)
└── 📁 Docs                       # Architectural Plans & Design Documents
```

### Dependency Graph (Clean Architecture Rule)
```
      [ Huwiyati.API ]
             │
             ▼
   [ Huwiyati.Infrastructure ] ──┐
             │                   │
             ▼                   ▼
    [ Huwiyati.Application ] ────┘
             │
             ▼
       [ Huwiyati.Domain ]
```

---

## 🛠️ Technology Stack

| Layer | Technologies & Libraries |
|---|---|
| **Framework** | .NET 9 (C# 13) |
| **API** | ASP.NET Core Web API, RESTful, OpenAPI / Swagger |
| **Data Access** | Entity Framework Core 9, SQL Server, Fluent Configuration |
| **Security & Auth** | ASP.NET Core Identity, JWT (JSON Web Tokens), Refresh Token Rotation |
| **AI & RAG** | Google Gemini REST API, Local Arabic Lexical + Optional Semantic RAG |
| **Validation** | FluentValidation with Automatic Pipeline Filters |
| **Architecture** | Clean Architecture, Service Abstractions, Domain Events |

---

## 🚀 Getting Started

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Microsoft SQL Server](https://www.microsoft.com/en-us/sql-server/) (or LocalDB / Docker container)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (v17.12+) or [VS Code](https://code.visualstudio.com/) with C# Dev Kit

### Installation & Setup

1. **Clone the Repository**
   ```bash
   git clone https://github.com/Musab-program/Huwiyati.git
   cd Huwiyati
   ```

2. **Configure Database & Secrets**
   Review `Huwiyati.API/appsettings.json` and adjust `ConnectionStrings:DefaultConnection` for your SQL Server instance.
   In development, store sensitive keys securely using .NET User Secrets (never commit secrets):
   ```bash
   dotnet user-secrets --project Huwiyati.API set "JwtSettings:SecretKey" "<your-jwt-secret>"
   dotnet user-secrets --project Huwiyati.API set "EmailSettings:Password" "<your-smtp-password>"
   dotnet user-secrets --project Huwiyati.API set "ChatbotSettings:ApiKey" "<your-gemini-api-key>"
   ```

3. **Apply Database Migrations**
   ```bash
   dotnet ef database update --project Huwiyati.Infrastructure --startup-project Huwiyati.API
   ```

4. **Run the Application**
   ```bash
   dotnet run --project Huwiyati.API
   ```
   Navigate to the Swagger UI path (`/swagger`) to explore the interactive API documentation.

---

## 📡 API Endpoints Overview

### 🔑 Authentication (`api/v1/auth`)
- `POST /api/v1/auth/register` - Register a new citizen account with civil registry verification and initial device binding.
- `POST /api/v1/auth/verify-otp` - Verify registration OTP and mark the registering device as trusted.
- `POST /api/v1/auth/login` - Authenticate credentials (case-insensitive role check), validate device trust, and return user profile including `Email`.
- `POST /api/v1/auth/verify-device` - Verify unrecognized hardware device via OTP challenge.
- `POST /api/v1/auth/refresh-token` - Renew session token pair via refresh token rotation.

### 🔒 Password Management (`api/v1/password`)
- `POST /api/v1/password/forgot-password` - Request password reset OTP.
- `POST /api/v1/password/verify-reset-code` - Verify password reset OTP code.
- `POST /api/v1/password/reset-password` - Set a new password using a verified reset code.

### 👤 Profile & Devices (`api/v1/profile`)
- `POST /api/v1/profile/change-email/request` & `confirm` - Dual-phase email update.
- `POST /api/v1/profile/change-phone/request` & `confirm` - Dual-phase phone update.
- `POST /api/v1/profile/request-otp`, `deactivate-account`, `reactivate-account` - Account lifecycle actions.
- `GET /api/v1/profile/devices`, `GET /api/v1/profile/devices/{id}`, `POST /api/v1/profile/remove-device` - Manage and revoke trusted devices.

### 🤖 AI Chatbot (`api/v1/chatbot`)
- `POST /api/v1/chatbot/messages` - Send a citizen inquiry and receive a RAG-grounded AI response (`Citizen` role).
- `GET /api/v1/chatbot/messages` - Retrieve paginated message history for the citizen's conversation (`Citizen` role).

### 🪪 Citizen Portal, Documents & Verification
- **Citizen Portal**: `GET /api/v1/citizen/profile`, `GET /api/v1/citizen/documents/*`, `GET /api/v1/citizen/family/my-family-cards`
- **Service Requests**: `api/v1/citizen/service-requests` & `api/v1/employee/service-requests`
- **Documents & Civil Registry**: `api/v1/national-id-cards`, `api/v1/passports`, `api/v1/travel-records`, `api/v1/birth-certificates`, `api/v1/death-certificates`, `api/v1/families`, `api/v1/person`
- **Verification, Files & Notifications**: `GET /api/v1/verification/{payload}`, `POST /api/v1/files/*`, `GET/PATCH /api/v1/notifications`

### 🏢 Organizations, Branches & Staff (`api/v1/branches`, `admins`, `employees`, `users-management`, `service-centers-lookup`)
- `GET /api/v1/branches/organizations`, `GET/POST/PUT/DELETE /api/v1/branches` - Manage organizations and regional branches.
- `GET /api/v1/service-centers-lookup` - Public active organizations and branch lookup.
- `api/v1/admins` & `api/v1/employees` - Staff management and dual-step SuperAdmin transfer.
- `GET /api/v1/users-management/citizen-status/{nationalNumber}`, `POST /api/v1/users-management/activate-citizen`, `GET /api/v1/users-management/all-users` - Staff citizen activation and auditing.

---

## 🔒 Security Best Practices Implemented
- **Data Protection**: Strict encapsulation of Domain entities; external modification restricted through dedicated use cases.
- **Deceased Citizen Protection**: Systematic rejection of any issuance, registration, renewal, or activation against deceased individuals.
- **Clean Separation of Concerns**: Strict decoupled modules adhering to the Single Responsibility Principle (SRP).

---

## 📄 License
This software and its documentation are proprietary and confidential. Unauthorized copying, distribution, modification, or commercial exploitation is strictly prohibited.
