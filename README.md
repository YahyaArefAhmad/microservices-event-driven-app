# Microservices E-Commerce System

<p align="center">
  <img src="https://raw.githubusercontent.com/dotnet/brand/main/logo/dotnet-logo.svg" width="180" alt=".NET Logo">
</p>

A robust, distributed e-commerce backend system built using **.NET Core**, designed around a **Microservices Architecture** with an **API Gateway**, asynchronous event-driven messaging via **RabbitMQ**, and containerized deployment using **Docker Compose**.

## 🚀 Features

### Core Functionality

- **API Gateway Routing**: Single-entry point managing request routing and security across services
- **User & Loyalty Management**: User authentication, profiles, and automated loyalty points tracking
- **Product Catalog**: Independent service managing product inventories and details
- **Order Processing**: Asynchronous order creation triggering cross-service workflows
- **Inventory Control**: Real-time stock management synced seamlessly via message queues
- **JWT Authentication**: Centralized security and token validation via Ocelot Gateway

### Technical Features

- **Microservices Architecture**: Decoupled, independently scalable service boundaries
- **Asynchronous Messaging**: Event-driven architecture using RabbitMQ (Fanout & Direct Exchanges)
- **Containerization**: Fully containerized environment using Docker & Docker Compose
- **API Testing**: Rigorously tested endpoints via Postman collections
- **Database per Service**: Isolated SQLite database instances maintaining domain boundaries

## 🛠️ Tech Stack

- **Framework**: .NET Core (C#)
- **API Gateway**: Ocelot Gateway
- **Message Broker**: RabbitMQ
- **Database & ORM**: SQLite / Entity Framework Core
- **Containerization**: Docker & Docker Compose
- **API Client**: Postman

## 📋 Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) installed and running
- [.NET SDK](https://dotnet.microsoft.com/download) (optional, for local development)
- [Postman](https://www.postman.com/) (for API testing)

## 🔧 Installation & Setup

1. Clone the repository

```bash
git clone [https://github.com/YOUR_USERNAME/YOUR_REPOSITORY_NAME.git](https://github.com/YOUR_USERNAME/YOUR_REPOSITORY_NAME.git)
cd YOUR_REPOSITORY_NAME
```

2. Build and run using Docker Compose
```bash
docker-compose up --build
```

3. Verify Gateway and Services:
   - **Ocelot API Gateway**: http://localhost:5000 (or your configured gateway port)
   - **RabbitMQ Dashboard**: http://localhost:15672 (Default login: guest / guest)


## 📁 System Architecture & Microservices


```text
                        +------------------------+
                        |   Client / Postman     |
                        +-----------+------------+
                                    |
                                    v
                        +------------------------+
                        |  Ocelot API Gateway    |
                        |   (Port Routing & JWT) |
                        +-----------+------------+
                                    |
          +-------------------------+-------------------------+
          |                         |                         |
          v                         v                         v
+------------------+      +------------------+      +------------------+
|   User Service   |      | Product Service  |      |  Order Service   |
+--------+---------+      +------------------+      +--------+---------+
         |                                                   |
         | (Listens for events)         (Publishes events)  |
         +--------------------+       +----------------------+
                              |       |
                              v       v
                        +------------------------+
                        |   RabbitMQ Broker      |
                        |  (OrderCreated Event)  |
                        +-----------+------------+
                                    |
                                    v (Listens for events)
                        +------------------------+
                        |   Inventory Service    |
                        +------------------------+
```
