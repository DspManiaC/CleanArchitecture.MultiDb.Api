
# MultiDbApi - Clean Architecture with Dynamic DB Providers

A robust .NET Web API project implementing **Clean Architecture**, **Dapper**, and **Dynamic Database Switching** (PostgreSQL & MSSQL). Designed to handle multiple database providers seamlessly while maintaining a strictly decoupled codebase.

## 🚀 Key Features

* **Clean Architecture:** Strict separation of concerns (Domain, Application, Infrastructure, API).
* **Multi-Database Support:** Dynamically switch between **MySQL**, **PostgreSQL**, and **SQL Server** via configuration without code changes.
* **Factory Pattern:** Implements a custom `IDbConnectionFactory` to handle connection creation.
* **Global Logging:** Middleware-based logging that captures every Request/Response into a database.
* **Global Authentication:** JWT-based security enforced globally on all endpoints by default.
* **Dapper ORM:** High-performance data access.

## 🛠 Tech Stack

* **Framework:** .NET 9 / .NET 10 (Preview)
* **Language:** C#
* **ORM:** Dapper
* **Databases:** PostgreSQL, SQL Server, MySQL
* **Documentation:** Swagger / OpenAPI
* **Security:** JWT Bearer Authentication

## 📂 Project Structure


📦 src
 ┣ 📂 Domain           # Enterprise Logic (Entities, Repository Interfaces, Constants)
 ┣ 📂 Application      # Business Logic (DTOs, Infra Interfaces)
 ┣ 📂 Infrastructure   # External Concerns (Dapper, Logging, DB Factory)
 ┗ 📂 Api              # Entry Point (Controllers, Middleware, Config)



## ⚙️ Configuration (`appsettings.json`)

The magic happens here. Define connection strings and map them to their specific providers (`mssql`, `postgres`, `mysql`).

```json
{
  "ConnectionStrings": {
    "sales97": "Host=localhost;Database=sales97;Username=postgres;Password=admin;",
    "dhruvlog": "Server=localhost;Database=dhruvlog;Integrated Security=True;TrustServerCertificate=True;"
  },
  "DatabaseProviders": {
    "sales97": "postgres",
    "dhruvlog": "mssql"
  }
}

```

## 🏃‍♂️ Getting Started

### 1. Prerequisites

* .NET SDK (Latest)
* PostgreSQL / SQL Server running locally
* Postman or Browser

### 2. Database Setup

Create the logging table in your **Log Database** (e.g., PostgreSQL):

```sql
CREATE TABLE apilogs (
    id SERIAL PRIMARY KEY,
    path VARCHAR(255),
    method VARCHAR(10),
    requestbody TEXT,
    responsebody TEXT,
    timestamp TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);


### 3. Access Swagger

Once running, navigate to:
`https://localhost:7123/swagger/index.html` (Check terminal for exact port)

## 🧪 How to Test

1. **Login:** Use the `/login` endpoint (anonymous allowed) to generate a dummy JWT.
2. **Authorize:** Click the "Authorize" button in Swagger and paste `Bearer <your_token>`.
3. **Execute:** Call the `Sales` endpoint.
* The API checks `appsettings.json`.
* It creates a connection to **PostgreSQL** (or MSSQL).
* It returns data.
* It logs the transaction to the **Log Database**.


This is a critical addition. Since you are using three different database engines (SQL Server, MySQL, PostgreSQL), you must follow strict rules to ensure your SQL runs on all of them without crashing.

Add this section to your **Developer Handbook**.

---

## 4. 🗄️ Database & Query Rules (Multi-Provider Compatibility)

To ensure our application works seamlessly across **SQL Server (MSSQL)**, **PostgreSQL**, and **MySQL**, developers must adhere to the following standards.

### A. Table & Entity Guidelines

1. **Naming Convention:**
* **Database Tables:** Use **snake_case** (lowercase with underscores) for table and column names.
* *Why?* PostgreSQL forces unquoted identifiers to lowercase. MSSQL and MySQL are case-insensitive by default. `snake_case` is the only format that works safely on all three without "quoting" hell.
* *Example:* `user_id`, `created_at`, `sales_orders`.


* **C# Entities:** Use **PascalCase**.
* *Example:* `UserId`, `CreatedAt`, `SalesOrders`.


* **Mapping:** Dapper is **case-insensitive** by default when mapping columns to properties, so `user_id` (DB) will automatically map to `UserId` (C#).


2. **Data Types:**
* Avoid provider-specific types (e.g., `jsonb` in Postgres, `hierarchyid` in MSSQL) unless absolutely necessary.
* Use standard types:
* `INT` / `BIGINT`
* `VARCHAR(n)` / `TEXT`
* `DECIMAL(p,s)` (for money)
* `TIMESTAMP` / `DATETIME`

---

### B. Query Writing Rules (The "Gold Standard")

When writing SQL in Dapper Repositories, follow these rules to maintain compatibility.

#### **Rule 1: Use ANSI SQL (The Common Language)**

Do not use proprietary syntax. Write standard SQL that works everywhere.

* ✅ **Good:** `SELECT * FROM sales_orders JOIN users ON sales_orders.user_id = users.id`
* ❌ **Bad (MSSQL specific):** `SELECT TOP 10 * FROM ...`
* ❌ **Bad (MySQL specific):** `SELECT * FROM ... LIMIT 10, 5`

#### **Rule 2: Parameters are Universal**

Always use the `@ParameterName` syntax.

* **Dapper Magic:** Dapper automatically translates `@Id` to the correct format for the specific provider (e.g., it handles the nuances for you).
* **Code:**
```csharp
// Works on MySQL, MSSQL, and Postgres via Dapper
var sql = "SELECT * FROM products WHERE price > @MinPrice";
await db.QueryAsync(sql, new { MinPrice = 100 });

```



#### **Rule 3: Handling Pagination (The Tricky Part)**

Pagination syntax differs significantly (`TOP` vs `LIMIT` vs `OFFSET`).
**Solution:** Use the `OFFSET-FETCH` syntax (SQL Standard 2008+). It is supported by:

* SQL Server (2012+)
* PostgreSQL
* MySQL (8.0+)

**The Standard Query Pattern:**

```sql
SELECT * FROM sales_orders
ORDER BY created_at DESC
OFFSET @Skip ROWS
FETCH NEXT @Take ROWS ONLY;

```

* *Note: If you are using very old MySQL versions (<8.0), you must write a `switch` statement in your repository to swap this string.*

#### **Rule 4: Dates & Times**

* **Storage:** Always store dates in **UTC**.
* **Retrieval:** Postgres returns `DateTime` as "Unspecified" kind. Ensure your DTOs handle this if you need strict timezone logic.

#### **Rule 5: Identifier Quoting**

Avoid using reserved keywords (like `User`, `Order`, `Group`) as table names.

* If you *must* quote, do not use `[` or ``` or `"`.
* **Solution:** Rename the table (e.g., `app_users`, `sales_orders`). Quoting is the #1 cause of cross-database incompatibility.

---

### C. Repository Implementation Example

Here is how a robust, multi-db compatible Repository method looks.

**File:** `Infrastructure/Repositories/PresetssRepository.cs`

```csharp
public async Task<IEnumerable<SalesOrder>> GetSales(int page, int pageSize)
{
    using var db = _dbFactory.CreateConnection(DbNames.SalesDb);
    
    // 1. Calculate Pagination
    var skip = (page - 1) * pageSize;

    // 2. Use ANSI Standard SQL (Works on PG, MSSQL 2012+, MySQL 8+)
    // Note: ORDER BY is mandatory for OFFSET/FETCH to work consistently
    var sql = @"
        SELECT 
            id, 
            customer_name, 
            total_amount, 
            created_at 
        FROM sales_orders
        ORDER BY id
        OFFSET @Skip ROWS 
        FETCH NEXT @Take ROWS ONLY";

    // 3. Execute
    return await db.QueryAsync<SalesOrder>(sql, new { Skip = skip, Take = pageSize });
}

```
