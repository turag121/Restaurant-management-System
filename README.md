# Restaurant Management System (FoodX)

A desktop-based Restaurant Management System built with **C# (Windows Forms)** in **Visual Studio** and backed by **SQL Server**, developed for **CSC2210: Object Oriented Programming 2** at **American International University–Bangladesh (AIUB)**. The application streamlines restaurant operations across three user roles—**Customer**, **Employee**, and **Admin/Manager**—with role-based dashboards and database-backed workflows[cite: 1].

---

## Tech Stack

- **Language:** C#
- **Framework / UI:** Windows Forms (Desktop GUI)
- **IDE:** Visual Studio
- **Database:** SQL Server
- **Paradigm:** Object-Oriented Programming (OOP)[cite: 1]

---

## Key Features by Role

- **Customer**
  - Register, log in, update profile details, and recover/change credentials
  - Browse available menu items with prices, descriptions, and images
  - Select quantities, manage cart items, view total cost, choose payment methods, and place orders
- **Employee**
  - Log in to the employee dashboard
  - Add, update, search, and remove food menu items (including pricing, availability/quantity, and images)
  - View pending orders and update order status (accept/reject)
- **Admin / Manager**
  - Log in to the admin panel
  - View, search, block/unblock (activate/inactivate), and remove customer accounts
  - View, manage, and update employee salaries[cite: 1]

---

## Database Schema Overview

The SQL Server database models the core entities and relationships for users, menu items, and orders:

- `Customer` — stores customer profile, login/security fields, and account status
- `Employee` — stores employee details, salary, and security credentials
- `Admin` — stores administrator credentials and profile details
- `LogIn` — manages authentication IDs, credentials, security info, and roles
- `Food` — stores menu items, pricing, quantities, descriptions, images, and linked `EmployeeId`
- `Orders` — tracks customer orders, totals, timestamps, ordered items, delivery address, payment method, and payment status[cite: 1]
 
