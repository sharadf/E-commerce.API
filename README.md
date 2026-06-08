# E-commerce Backend API

A fully functional, secure, and scalable e-commerce backend platform built as a high-performance RESTful API. This project demonstrates modern software engineering practices, prioritizing separation of concerns, clean code principles, and containerized deployment.

## 🏗️ Architecture & Design Principles

* **Clean Architecture & SOLID:** Implemented to guarantee high maintainability, testability, and decoupling of core business logic from external frameworks.
* **Layered Architecture:** Clear separation across layers—including Controllers (Presentation), Services (Application/Business Logic), and Repositories (Data Access/Infrastructure).
* **API-First (Contract-First) Development:** The API endpoints, request/response models, and behaviors were fully designed and established before writing the implementation to ensure a robust system contract.

## 🚀 Key Features

* **Product & Category Management:** Complete CRUD operations for managing products with dynamic categorization, stock tracking, and image handling.
* **User Identity & Security:** Secure registration and authentication system leveraging JWT (JSON Web Tokens) with Role-Based Access Control (Admin vs. Customer).
* **Global Exception Handling:** Centralized middleware for catching and processing errors uniformly across the entire API.
* **API Documentation:** Interactive and fully documented endpoints using Swagger/OpenAPI.

## 🛠️ Tech Stack & Infrastructure

* **Framework:** .NET 8 Web API
* **ORM:** Entity Framework Core
* **Database:** PostgreSQL (with optimized One-to-Many and Many-to-Many relationships)
* **Containerization:** Fully dockerized development environment using **Docker** and **Docker Compose** for seamless environment replication and deployment.
