# Employee, Company & Product Management System (`employee_1`)

A college demo web application built with **ASP.NET Web Forms (C#)** and **SQL Server (LocalDB)** demonstrating session-based authentication, CRUD operations, image uploads, and a shared business logic layer (`emp_bl.cs`).

> **Note:** This is an academic/college practice project created for learning ASP.NET Web Forms and ADO.NET fundamentals.

---

## Features

* **Authentication & Session Management**
  * User login via `Login.aspx` using email and password stored in `Emp_tbl`
  * Session protection on `Dashboard.aspx` with automatic redirect to login if unauthenticated
  * Logout functionality that clears and abandons the active session
* **Dashboard (`Dashboard.aspx`)**
  * Displays the logged-in user's name
  * Quick navigation to Employee, Company, and Product management modules
* **Employee Management (`employee.aspx`)**
  * Add, view, edit, and delete employee records
  * Profile image upload saved to `Image_Upload/`
* **Company Management (`Admin/Manage_Company.aspx`)**
  * Add, view, edit, and delete company records
  * Company logo upload saved to `Image_Upload/Cmp/`
* **Product Management (`Admin/Manage_Products.aspx`)**
  * Add, view, edit, and delete product records
  * Product image upload saved to `Image_Upload/Product/`

---

## Tech Stack

* **Frontend:** ASP.NET Web Forms (`.aspx`), HTML5, CSS3
* **Backend:** C#, ADO.NET (`System.Data.SqlClient`)
* **Database:** SQL Server LocalDB (`App_Data/emp_db.mdf`)
* **IDE:** Visual Studio (IIS Express)

---

## Project Structure

```text
employee_1/
├── Admin/
│   ├── Manage_Company.aspx(.cs)
│   └── Manage_Products.aspx(.cs)
├── App_Data/
│   └── emp_db.mdf
├── Image_Upload/
│   ├── Cmp/
│   └── Product/
├── Dashboard.aspx(.cs)
├── emp_bl.cs
├── employee.aspx(.cs)
├── Login.aspx(.cs)
├── packages.config
└── Web.config
