# 🍔 Food Delivery System — Enterprise-Grade Backend Solution

<p align="center">
  <img src="https://img.shields.io/badge/.NET-Web%20API-512BD4?style=for-the-badge&logo=dotnet" />
  <img src="https://img.shields.io/badge/Architecture-Layered%20%2F%20Clean-blue?style=for-the-badge" />
  <img src="https://img.shields.io/badge/Status-Active%20Development-success?style=for-the-badge" />
  <img src="https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge" />
</p>

<p align="center">
  <b>A full-featured, production-oriented Food Delivery platform backend built with a strict layered architecture, robust authentication, and a real-world business workflow inspired by industry leaders such as Uber Eats, Talabat, and DoorDash.</b>
</p>

---

## 📌 Table of Contents

1. [Project Overview](#-project-overview)
2. [Why This Project Matters](#-why-this-project-matters)
3. [System Architecture](#-system-architecture)
4. [Project Layers — Detailed Breakdown](#-project-layers--detailed-breakdown)
5. [Core Business Domain](#-core-business-domain)
6. [Complete User Journey / Business Flow](#-complete-user-journey--business-flow)
7. [Order State Machine](#-order-state-machine)
8. [Entity Relationships](#-entity-relationships)
9. [Business Rules & Constraints](#-business-rules--constraints)
10. [Authentication & Identity Module](#-authentication--identity-module)
11. [Key Features Implemented](#-key-features-implemented)
12. [Technology Stack](#-technology-stack)
13. [Project Structure](#-project-structure)
14. [API Documentation (Swagger)](#-api-documentation-swagger)
15. [Localization & Multi-language Support](#-localization--multi-language-support)
16. [Email Notification System](#-email-notification-system)
17. [Design Patterns & Principles Applied](#-design-patterns--principles-applied)
18. [Getting Started](#-getting-started)
19. [Roadmap](#-roadmap)
20. [Author](#-author)

---

## 🧭 Project Overview

**Food Delivery System** is a comprehensive backend platform that simulates a real-world, multi-actor food delivery ecosystem. It connects four core roles — **Customers**, **Restaurants**, **Delivery Drivers (Captains)**, and **Administrators** — through a single, consistent, and fully traceable order lifecycle.

The project was intentionally engineered following **enterprise-grade software architecture principles**, separating concerns across **seven independent layers**, each with a single, well-defined responsibility. This structure mirrors the architecture used in real production systems, making the codebase scalable, testable, maintainable, and easy to extend.

This repository is built and maintained as a **professional portfolio project**, demonstrating hands-on expertise in:

- Clean, layered software architecture
- Secure authentication & identity management
- Complex relational data modeling
- Real-world business logic and workflow design
- RESTful API design and documentation
- Email-based communication workflows
- Multi-language application support

---

## 💡 Why This Project Matters

Food delivery platforms are among the most **architecturally demanding systems** in modern software engineering because they require:

- Coordinating **multiple independent actors** (Customer, Restaurant, Driver, Admin) in real time
- Managing a **strict, auditable state machine** for every order
- Guaranteeing **data consistency** (e.g., locking prices at order time)
- Supporting **scalability** as restaurants, drivers, and customers grow
- Providing a **secure, reliable authentication system** to protect user data

This project was built to demonstrate the ability to design, structure, and implement such a system correctly — from the database schema up to the exposed API — following industry best practices rather than tutorial-level shortcuts.

---

## 🏛 System Architecture

The solution follows a **Layered (N-Tier) Architecture**, heavily inspired by **Clean Architecture** principles, ensuring a strict **separation of concerns** and a **one-directional dependency flow**.

```
┌─────────────────────────────────────────────┐
│                   WebApi                     │  ← Presentation Layer (Controllers, Swagger)
├─────────────────────────────────────────────┤
│                     BL                       │  ← Business Logic Layer (Services, Rules)
├─────────────────────────────────────────────┤
│                     DAL                      │  ← Data Access Layer (DbContext, Repositories)
├─────────────────────────────────────────────┤
│                   Domain                     │  ← Entities / Database Models
├─────────────────────────────────────────────┤
│  AppResources │ FoodDeliverySystem │ Email   │  ← Cross-cutting concerns
│  (Localization)  (Shared/Core)   Templates   │
└─────────────────────────────────────────────┘
```

**Key architectural principle:** Each layer only knows about the layer directly beneath it. The `Domain` layer has **zero dependencies** on any other layer, keeping the core business entities pure and framework-agnostic.

---

## 🧩 Project Layers — Detailed Breakdown

The solution is composed of **seven distinct projects**, each isolated with a single responsibility:

### 1️⃣ `Domain`
The heart of the data model. Contains all database entities (tables) that represent the real-world objects of the system: `User`, `Order`, `Restaurant`, `MenuItem`, `Address`, `Driver`, `Payment`, `Review`, etc. This layer has no dependency on Entity Framework internals, business logic, or the web layer — it is purely the data contract of the system.

### 2️⃣ `DAL` (Data Access Layer)
Responsible for all direct interaction with the database. Hosts the `DbContext`, entity configurations (Fluent API), migrations, and repository implementations. This is the only layer allowed to "speak" directly to the database, ensuring that data access logic never leaks into business rules or controllers.

### 3️⃣ `BL` (Business Logic Layer)
The brain of the system. Implements all business rules, validation logic, and orchestration between entities — such as calculating order totals, validating that a cart belongs to a single restaurant, managing the order state machine, and coordinating driver assignment. This layer is completely decoupled from HTTP concerns.

### 4️⃣ `AppResources`
Dedicated to **localization and translation**. Centralizes all user-facing text (validation messages, success/error responses, email content) as resource files, enabling the entire system to support multiple languages without touching business or presentation code.

### 5️⃣ `FoodDeliverySystem`
The shared/core project containing cross-cutting utilities, constants, enums, extension methods, and shared contracts (DTOs/interfaces) consumed across multiple layers.

### 6️⃣ `FoodDeliverySystem.EmailTemplates`
A dedicated project for HTML email templates (account confirmation, password reset, order updates). Isolating templates in their own project keeps the presentation of transactional emails clean, reusable, and independently maintainable.

### 7️⃣ `WebApi`
The entry point of the system and the only layer exposed to the outside world. Hosts all RESTful controllers, request/response models, middleware, authentication configuration, and Swagger documentation. Responsible for translating HTTP requests into calls to the Business Logic layer and returning properly localized, user-friendly responses.

> **Architectural Benefit:** This separation allows any layer to be replaced, tested, or scaled independently. For example, the database provider in `DAL` could be swapped without touching a single line of business logic in `BL`, and the `WebApi` layer could be replaced with a different presentation technology (e.g., gRPC) with minimal friction.

---

## 🎯 Core Business Domain

At the center of the entire system lies a single, critical entity:

> ### 📦 **`Order`** — The heart of the platform

Every actor, every workflow, and every business rule in the system revolves around the lifecycle of an `Order`. The complete journey can be summarized as:

```
Customer places an order → Restaurant prepares it → Driver delivers it → Admin monitors everything
```

---

## 🔄 Complete User Journey / Business Flow

The system implements a full **15-stage order lifecycle**, covering every actor and every decision point from account creation to post-delivery feedback.

| Stage | Description |
|-------|-------------|
| **1. User Onboarding** | New users register; returning users log in. Establishes a known, authenticated `User` in the system. |
| **2. Location Context** | User selects or adds a delivery address, enabling nearby restaurant discovery, delivery fee calculation, and service availability checks. |
| **3. Restaurant Discovery** | User browses categories (e.g., Pizza, Burgers) and views restaurants that are open, within range, and matching the selected category. |
| **4. Restaurant Details** | User opens a restaurant profile to view its information, ratings, and full menu. |
| **5. Menu Interaction** | User selects menu items along with customizable options (e.g., size, extras — *Large Pizza with Extra Cheese*). |
| **6. Cart Management** | Selected items are aggregated into a cart with a preliminary price calculation. **Rule: a single cart may only contain items from one restaurant.** |
| **7. Order Creation** | Upon confirmation, the system creates an immutable **snapshot** of the cart, linking the `User`, `Address`, and `Restaurant`, and calculates the subtotal, delivery fee, and total. |
| **8. Payment Selection** | User selects a payment method (Cash or Online); the system records the payment status as `Pending` or `Paid`. |
| **9. Restaurant Notification** | The order is transmitted to the restaurant, which reviews the details and chooses to **Accept** or **Reject** it. |
| **10. Order Preparation** | Upon acceptance, the restaurant sets a preparation time and begins cooking. Order status updates to `Preparing`. |
| **11. Driver Assignment** | The system (or an admin) assigns the most suitable available driver based on proximity and availability. |
| **12. Pickup** | The driver travels to the restaurant and collects the order. Status updates to `Picked Up`. |
| **13. Delivery in Progress** | The driver heads toward the customer's location. Status updates to `Out For Delivery`. |
| **14. Delivery Completion** | The driver hands off the order to the customer. Status updates to `Delivered`. |
| **15. Post-Order Feedback** | The customer submits a rating and a written review for the completed order. |

---

## ⚙️ Order State Machine

The `Order` entity is governed by a **strict, auditable state machine**, ensuring that every order has exactly one valid status at any point in time, and that transitions between statuses are only triggered by the appropriate role.

```
Pending
   │
   ▼
Accepted ──────► Rejected  (Restaurant decision)
   │
   ▼
Preparing
   │
   ▼
Ready
   │
   ▼
Picked Up        (Driver action)
   │
   ▼
Out For Delivery (Driver action)
   │
   ▼
Delivered        (Driver action)
```

Each transition is owned by a specific role in the system:

- **Restaurant** → controls `Accepted / Rejected / Preparing / Ready`
- **Driver** → controls `Picked Up / Out For Delivery / Delivered`
- **System / Admin** → oversees and can intervene at any stage

---

## 🗂 Entity Relationships

The database schema is designed around clear, normalized relationships between the core entities:

```
User            (1) ──< (M) Orders
Restaurant      (1) ──< (M) Menu Items
Order           (1) ──< (M) Order Items   (immutable snapshot, not a live reference)
Order           (1) ──── (1) Address
Order           (1) ──── (1) Driver
Order           (1) ──── (1) Payment
```

**Key modeling decision:** `Order Items` are stored as a **snapshot** of the menu items at the time of order creation — not as live foreign-key references to the current menu. This guarantees historical accuracy even if the restaurant later changes its prices or removes items from the menu.

---

## ⚠️ Business Rules & Constraints

These rules are enforced at the **Business Logic Layer** to guarantee data integrity and real-world correctness:

1. ✅ **Single-restaurant orders** — an order (and its cart) may only contain items from one restaurant at a time.
2. ✅ **Immutable pricing** — prices are locked (snapshotted) at the moment the order is placed and never change retroactively.
3. ✅ **Mandatory address** — every order must be linked to a valid delivery address.
4. ✅ **Single active status** — an order can only exist in exactly one status at any given moment.
5. ✅ **Single driver per order** — each order is assigned to exactly one driver.
6. ✅ **Restaurant right of refusal** — restaurants retain the ability to reject an incoming order.

---

## 🔐 Authentication & Identity Module

A fully-featured, production-grade authentication and account management system has been implemented end-to-end:

- **User Registration** with server-side validation
- **User Login** with secure credential verification
- **Email Confirmation Flow**
  - Upon registration, a confirmation email is automatically dispatched via **Mailtrap** (SMTP testing environment)
  - The user clicks the confirmation link, which verifies the account and redirects to the application's home page
- **Forget Password Flow** — secure, token-based password reset process
- **Change Email Flow** — allows authenticated users to securely update their registered email address
- **Full Profile Management**
  - View personal profile data
  - Fully edit and update profile information
- **Consistent, Localized Response Messages** — every authentication action returns a clear, user-friendly, and translatable confirmation or error message via the `WebApi` and `AppResources` layers

---

## 🚀 Key Features Implemented

- 🔑 Complete **Authentication & Authorization** system
- 👤 Full **User Profile Management** (view/edit)
- 📧 **Automated transactional emails** (confirmation, password reset) via dedicated email templates
- 🌍 **Multi-language support** through a centralized resource layer
- 📑 **Interactive API documentation** via Swagger / OpenAPI
- 🏗 **Strict layered architecture** enabling scalability and testability
- 🛒 **Cart & Order management** logic with real-world business constraints
- 🔄 **Order lifecycle state machine** shared across Customer, Restaurant, and Driver roles
- 🧾 **Immutable order snapshotting** for historical pricing accuracy

---

## 🛠 Technology Stack

| Category | Technology |
|----------|------------|
| Framework | ASP.NET Core Web API (.NET) |
| Architecture | Layered / Clean Architecture (7 projects) |
| Data Access | Entity Framework Core |
| API Documentation | Swagger / OpenAPI |
| Authentication | ASP.NET Core Identity / Token-based Auth |
| Email Delivery (Dev/Test) | Mailtrap SMTP |
| Localization | Resource-based (.resx) Multi-language Support |
| Database | Relational Database (SQL Server) |
| Design Approach | Domain-Driven, Layered, SOLID-compliant |

---

## 📁 Project Structure

```
FoodDeliverySystem.sln
│
├── Domain/                          # Database entities & models
│
├── DAL/                             # DbContext, repositories, migrations
│
├── BL/                              # Business logic, services, validation
│
├── AppResources/                    # Localization / translation resources
│
├── FoodDeliverySystem/              # Shared core: DTOs, enums, constants, helpers
│
├── FoodDeliverySystem.EmailTemplates/  # HTML email templates
│
└── WebApi/                          # Controllers, Swagger, middleware, entry point
```

---

## 📖 API Documentation (Swagger)

The `WebApi` layer is fully documented and explorable through **Swagger UI**, providing:

- A complete, interactive catalog of all available endpoints
- Request/response schema definitions
- Built-in "Try it out" testing for every endpoint
- Authorization support for testing secured endpoints directly from the UI

Once the project is running locally, Swagger is accessible at:

```
https://localhost:{port}/swagger
```

---

## 🌐 Localization & Multi-language Support

All user-facing messages — validation errors, success confirmations, and email content — are centralized in the `AppResources` project. This design allows the entire platform to support multiple languages **without modifying any business or presentation logic**, simply by adding new resource files.

---

## ✉️ Email Notification System

Transactional emails are a first-class citizen in this system, isolated into their own dedicated project (`FoodDeliverySystem.EmailTemplates`) for maintainability:

- **Account Confirmation Email** — sent immediately after registration via Mailtrap, containing a secure confirmation link that redirects the user to the home page upon verification
- **Password Reset Email** — securely guides the user through resetting a forgotten password
- Templates are built as clean, reusable HTML, fully decoupled from business logic

---

## 🧠 Design Patterns & Principles Applied

- **Separation of Concerns (SoC)** — enforced through the 7-layer project structure
- **Single Responsibility Principle (SRP)** — each layer and each class has one clear purpose
- **Repository Pattern** — abstracts data access logic within the `DAL` layer
- **Dependency Injection** — used extensively across all layers for loose coupling and testability
- **DTO Pattern** — decouples internal domain entities from external API contracts
- **State Machine Pattern** — governs the `Order` lifecycle in a controlled, predictable manner
- **Snapshot Pattern** — preserves historical accuracy of order pricing and content

---

## ⚡ Getting Started

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download) (latest LTS version recommended)
- SQL Server (or compatible relational database engine)
- A [Mailtrap](https://mailtrap.io/) account for email testing (development environment)

### Installation

```bash
# Clone the repository
git clone https://github.com/<your-username>/FoodDeliverySystem.git

# Navigate to the WebApi project directory
cd FoodDeliverySystem/WebApi

# Restore dependencies
dotnet restore

# Apply database migrations
dotnet ef database update --project ../DAL

# Run the application
dotnet run
```

Once running, navigate to `/swagger` to explore and test all available endpoints.

---

## 🗺 Roadmap

- [ ] Restaurant management module (menu CRUD, availability toggling)
- [ ] Real-time order tracking (SignalR / WebSockets)
- [ ] Driver mobile application integration
- [ ] Admin dashboard for full system monitoring
- [ ] Payment gateway integration (online payments)
- [ ] Ratings & reviews analytics
- [ ] Unit & integration test coverage expansion

---

## 👨‍💻 Author

Developed and architected as a professional portfolio project demonstrating enterprise-level backend engineering practices, layered architecture design, and real-world business logic implementation.

---

<p align="center">
  <i>Built with precision, structured for scale.</i>
</p>