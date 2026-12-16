# Inventory Manager (C# Console Application)

## 1. System Overview
A C# (.NET 8+) console-based inventory management system featuring role-based authentication, input validation, JSON/in-memory persistence, and an embedded automated regression test suite.

## 2. Architecture
* **Language:** C# (.NET 8 / .NET 10 compatible)
* **UI Layer:** Interactive Console Menu (`Program.Main`)
* **Service Layer:** `InventoryService` (Validation & Role-Based Authorization)
* **Data Layer:** `DataStore` (JSON file persistence via `System.Text.Json` with automatic in-memory fallback for restricted online sandboxes)
* **Testing:** Embedded `TestRunner` class (`Option 6`)

## 3. Prerequisites
* Any modern web browser + access to an online C# compiler (e.g., .NET Fiddle, JDoodle, or OnlineCompiler.io) **OR** local .NET 8 SDK.

## 4. Clean-Start Setup & Execution
1. Open the shared compiler link: `[Insert Your Online Compiler Share URL]` (or copy `Program.cs` from this repository into any online C# compiler).
2. Click **Run / Execute**.
3. *(If your online compiler uses a separate **Input / Stdin** box instead of live typing)*, paste the following test sequence into the Input box before clicking Run:
   ```text
   6
   1
   admin_test
   123
   2
   7
