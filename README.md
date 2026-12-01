# 🍰 Distribuidora Gourmet – Inventory, Production & Sales System (C#)
 
A C# Windows Forms system developed as part of the Advanced Programming course at UNED. It manages ingredients, products, recipes, cashiers, customers, production and sales for a food distributor. The project was built in **two stages**: first as a layered desktop app using only in-memory object arrays, and then evolved into a **client/server application** with a multithreaded TCP server and a SQL Server database.
 
## 🚀 Features
 
### Stage 1 – Desktop app with in-memory arrays
- Register ingredients, products, recipes, cashiers and customers, with validated input fields:
  - Unique IDs, non-empty names, positive prices and costs
  - Date rules (no future dates, cashiers must be adults, hire date after birth date)
  - Active/Inactive status for products and customers
- Recipes: link each product to one or more ingredients with the quantity required per unit (no duplicate ingredients per product, no recipes for inactive products).
- Production:
  - Checks that there is enough stock of every ingredient before producing (required quantity × amount to produce)
  - Shows a clear message naming the missing ingredient if stock is insufficient
  - Automatically deducts ingredient stock and calculates production cost
- Sales:
  - Validates active customer, registered cashier and available production
  - Calculates subtotal, 13% tax and total automatically
  - Decreases the available quantity of the selected production
- Read-only queries for every entity in DataGridViews, showing the related objects' data (e.g. a sale shows customer, cashier and product names, not just IDs).
- Capacity control: each array has a maximum size and the system blocks new records with a clear message when it is full.
 
### Stage 2 – Client/Server with SQL Server
- **Server app**
  - Listens on TCP (127.0.0.1:14502) and serves multiple clients at the same time using threads
  - The only component with direct access to the SQL Server database
  - Admin interface to register and query all entities
  - Real-time event log: client connections/disconnections, processed sales, queries and errors
  - Synchronization (locks) to prevent overselling when several clients order at the same time
- **Client app**
  - Connects/disconnects from the server over TCP
  - Customer login by ID: the server validates that the customer exists and is active before enabling any option
  - Online orders: the server validates the order, calculates amounts, saves the sale (type "En Línea", no cashier) and updates available production
  - Purchase history: each customer can only see their own sales; online orders show "Sin cajero"
 
## 🛠️ Technologies
- C# (.NET) with Visual Studio Community 2026
- Windows Forms
- OOP: encapsulation, inheritance and polymorphism
- Exception handling with try-catch and clear user messages
- Layered architecture with separate projects (Entities, Data Access, Business Logic, Presentation)
- Stage 1: fixed-size object arrays only (no generic collections, LINQ or lambdas)
- Stage 2:
  - SQL Server Express + SQL Server Management Studio
  - ADO.NET with parameterized queries
  - Generic collections (List<T>) as DataSource for ComboBoxes and DataGridViews (no DataSet/DataTable)
  - Connection string with Windows integrated security, defined in App.config
  - TCP networking (TcpListener / TcpClient)
  - Multithreading and synchronization with locks
 
## 📂 Project Structure
- **v1-Desktop-InMemory/** → Stage 1 solution (Proyecto1.slnx)
  - CapaEntidades → entity classes: Ingrediente, Producto, RecetaProducto, Cajero, Cliente, Produccion, Venta
  - CapaAccesoDatos → object arrays with capacity control, one data class per entity
  - CapaLogicaNegocio → validations, business rules, production and sales calculations
  - CapaPresentacion → Windows Forms (registration, production, sales and query forms)
- **v2-Client-Server-SQL/** → Stage 2 solution (Proyecto2.slnx)
  - CapaEntidades → entity classes shared by the server and the client
  - CapaAccesoDatos → SQL Server access with ADO.NET
  - CapaLogicaNegocio → validations, business rules, production and sales calculations
  - ServidorGourmet → TCP server: listens for clients, handles each one in its own thread, admin forms and real-time event log
  - ClienteGourmet → client app: login, online orders and purchase history
 
## ▶️ How to Run (Stage 2)
1. Create the database in SQL Server (Express) using SSMS.
2. Check the connection string in the server's App.config.
3. Run the **Server** project first and start listening.
4. Run one or more **Client** instances, connect, and log in with an active customer ID.
   
**Create the database in SQL Server Express using the creation script provided by the course (not included in this repository, as it is UNED course material). 
 
## 📊 Example Calculations
- Production: 3 cappuccinos with 20 g coffee, 200 ml milk and 10 g sugar per unit → consumes 60 g coffee, 600 ml milk and 30 g sugar.
- Sale: 2 cappuccinos at ₡1800 → Subtotal ₡3600, Tax (13%) ₡468, Total ₡4068.
 
## 🎯 Learning Outcomes
This project demonstrates:
- Evolving the same system from an in-memory desktop app into a client/server architecture
- Designing a layered solution with separate projects and shared entities
- Modeling relationships as objects in code while using foreign keys in the database
- Accessing SQL Server with ADO.NET
- Building a multithreaded TCP server that handles several clients at once
- Preventing race conditions in concurrent orders with synchronization
- Applying business rules for inventory, production costs and sales
