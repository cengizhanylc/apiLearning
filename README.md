# 🚀 ASP.NET Core Web API Learning Journey

> "A sandbox repository documenting my progress from basic endpoints to enterprise-level backend architecture."

## 📌 About This Repository
This repository is my personal workspace for learning and experimenting with **ASP.NET Core Web API**. It is built alongside a comprehensive [Web API Tutorial Series](https://youtube.com/playlist?list=PL2gZB_AT1f5bamKW97FvomAWKS4-xf9dO), serving as a hands-on environment to translate theoretical concepts into functional code.

Rather than a single polished final product, this is a **living laboratory** where I test architectural patterns, database operations, and API integrations as I progress in my engineering studies.

## 🛠️ Tech Stack & Tools
* **Language:** C#
* **Framework:** .NET (ASP.NET Core Web API)
* **Database:** PostgreSQL (via Npgsql)
* **ORM:** Entity Framework Core (Code-First Approach)
* **Data Mapping:** AutoMapper

## 🏗️ Architectural Patterns & Concepts Explored
This project is structured to practice clean code and scalable architecture. Key implementations include:
* **Repository Pattern:** Implementation of `IGenericRepository` to abstract database operations and keep controllers clean.
* **Service Layer:** Utilizing an `IProductService` to handle business logic independently from the API endpoints.
* **DTOs (Data Transfer Objects):** Using distinct models (like `ProductDto`, `ProductSaveDto`) to prevent over-posting and separate domain models from API contracts.
* **Dependency Injection (DI):** Managing the lifecycle of services, repositories, and the database context.
* **Entity Framework Migrations:** Managing database schemas programmatically.

## 👨‍💻 About The Developer
I am a first-year **Information Systems Engineering** student. I am passionate about backend development, systems architecture, and building efficient solutions. This repository is part of my daily routine to solidify my foundational engineering skills and Object-Oriented Programming (OOP) principles.

---
*Status: Active & Continuous Learning ⚙️*