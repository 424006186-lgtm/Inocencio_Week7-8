using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace OnlineCompilerSystem
{
    public class User
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "Staff";
    }

    public class InventoryItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

    public class DataStore
    {
        private readonly string _dbFile = "synthetic_db.json";
        public List<User> Users { get; private set; } = new();
        public List<InventoryItem> Items { get; private set; } = new();

        public DataStore()
        {
            SeedSyntheticData();
            SaveToDisk();
        }

        private void SeedSyntheticData()
        {
            Users = new List<User>
            {
                new User { Username = "admin_test", Password = "123", Role = "Admin" },
                new User { Username = "staff_test", Password = "123", Role = "Staff" }
            };

            Items = new List<InventoryItem>
            {
                new InventoryItem { Id = 1, Name = "Wireless Mouse", Quantity = 25, Price = 19.99m },
                new InventoryItem { Id = 2, Name = "USB-C Hub", Quantity = 12, Price = 34.50m }
            };
        }

        public void SaveToDisk()
        {
            try
            {
                string json = JsonSerializer.Serialize(Items, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_dbFile, json);
            }
            catch
            {
            }
        }

        public List<InventoryItem> LoadFromDisk()
        {
            try
            {
                if (File.Exists(_dbFile))
                {
                    string json = File.ReadAllText(_dbFile);
                    return JsonSerializer.Deserialize<List<InventoryItem>>(json) ?? Items;
                }
            }
            catch { }
            return Items;
        }
    }

    public class InventoryService
    {
        private readonly DataStore _db;
        public User? CurrentUser { get; private set; }

        public InventoryService(DataStore db) => _db = db;

        public bool Login(string username, string password)
        {
            var user = _db.Users.FirstOrDefault(u =>
                u.Username.Equals(username?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);
            if (user != null)
            {
                CurrentUser = user;
                return true;
            }
            return false;
        }

        public void Logout() => CurrentUser = null;

        public (bool Success, string Message) AddItem(string name, int qty, decimal price)
        {
            if (CurrentUser == null) return (false, "Access Denied: Please log in.");
            if (string.IsNullOrWhiteSpace(name)) return (false, "Validation Error: Item name cannot be empty.");
            if (qty < 1 || qty > 10000) return (false, "Validation Error: Quantity must be between 1 and 10,000.");
            if (price < 0) return (false, "Validation Error: Price cannot be negative.");

            int nextId = _db.Items.Any() ? _db.Items.Max(i => i.Id) + 1 : 1;
            _db.Items.Add(new InventoryItem { Id = nextId, Name = name.Trim(), Quantity = qty, Price = price });
            _db.SaveToDisk();
            return (true, $"Success: Added '{name.Trim()}' (ID: {nextId}).");
        }

        public List<InventoryItem> GetAllItems() => _db.LoadFromDisk();

        public (bool Success, string Message) UpdateQuantity(int id, int newQty)
        {
            if (CurrentUser == null) return (false, "Access Denied: Please log in.");
            if (newQty < 0 || newQty > 10000) return (false, "Validation Error: Quantity must be between 0 and 10,000.");

            var item = _db.Items.FirstOrDefault(i => i.Id == id);
            if (item == null) return (false, $"Not Found: No item with ID {id}.");

            item.Quantity = newQty;
            _db.SaveToDisk();
            return (true, $"Success: Updated ID {id} quantity to {newQty}.");
        }

        public (bool Success, string Message) DeleteItem(int id)
        {
            if (CurrentUser == null) return (false, "Access Denied: Please log in.");
            if (CurrentUser.Role != "Admin")
                return (false, "Permission Denied (403): Only Admin users can delete records.");

            var item = _db.Items.FirstOrDefault(i => i.Id == id);
            if (item == null) return (false, $"Not Found: No item with ID {id}.");

            _db.Items.Remove(item);
            _db.SaveToDisk();
            return (true, $"Success: Deleted item ID {id}.");
        }
    }

    public static class TestRunner
    {
        public static void RunAllTests()
        {
            Console.WriteLine("\n=== RUNNING AUTOMATED REGRESSION & VERIFICATION TESTS ===");
            int passed = 0, total = 0;

            void Assert(string testName, bool condition)
            {
                total++;
                if (condition) { passed++; Console.WriteLine($"[PASS] {testName}"); }
                else { Console.WriteLine($"[FAIL] {testName}"); }
            }

            var service = new InventoryService(new DataStore());

            Assert("T1: Valid Staff Login", service.Login("staff_test", "123") && service.CurrentUser?.Role == "Staff");

            var badAdd = service.AddItem("Test Monitor", -5, 100m);
            Assert("T2: Reject Negative Quantity", !badAdd.Success && badAdd.Message.Contains("Validation Error"));

            var goodAdd = service.AddItem("Mechanical Keyboard", 15, 79.99m);
            var refreshedList = service.GetAllItems();
            Assert("T3: Create & Refresh Persistence", goodAdd.Success && refreshedList.Any(i => i.Name == "Mechanical Keyboard"));

            var updateRes = service.UpdateQuantity(3, 20);
            Assert("T4: Update Existing Quantity", updateRes.Success && service.GetAllItems().First(i => i.Id == 3).Quantity == 20);

            var staffDelete = service.DeleteItem(3);
            Assert("T5: Block Staff from Admin Delete", !staffDelete.Success && staffDelete.Message.Contains("Permission Denied"));

            service.Logout();
            service.Login("admin_test", "123");
            var adminDelete = service.DeleteItem(3);
            Assert("T6: Allow Admin Delete", adminDelete.Success && !service.GetAllItems().Any(i => i.Id == 3));

            Console.WriteLine($"=== TEST SUMMARY: {passed}/{total} PASSED ===\n");
        }
    }

    public class Program
    {
        public static void Main()
        {
            var db = new DataStore();
            var service = new InventoryService(db);

            while (true)
            {
                Console.WriteLine("\n==========================================");
                Console.WriteLine("   INVENTORY MANAGER (ONLINE C# EDITION)  ");
                Console.WriteLine($"   User: {(service.CurrentUser != null ? $"{service.CurrentUser.Username} ({service.CurrentUser.Role})" : "Guest")}");
                Console.WriteLine("==========================================");
                Console.WriteLine("1. Login (admin_test / staff_test, pass: 123)");
                Console.WriteLine("2. View All Items (Refresh Data)");
                Console.WriteLine("3. Add New Item");
                Console.WriteLine("4. Update Item Quantity");
                Console.WriteLine("5. Delete Item (Admin Only)");
                Console.WriteLine("6. Run Automated Test Suite");
                Console.WriteLine("7. Exit");
                Console.Write("Select option: ");

                string? choice = Console.ReadLine();
                if (choice == null || choice == "7") break;

                switch (choice.Trim())
                {
                    case "1":
                        Console.Write("Username: ");
                        string u = Console.ReadLine() ?? "";
                        Console.Write("Password: ");
                        string p = Console.ReadLine() ?? "";
                        Console.WriteLine(service.Login(u, p) ? "Login successful!" : "Invalid credentials.");
                        break;

                    case "2":
                        Console.WriteLine("\n--- CURRENT INVENTORY ---");
                        foreach (var item in service.GetAllItems())
                            Console.WriteLine($"ID: {item.Id} | {item.Name} | Qty: {item.Quantity} | ${item.Price:F2}");
                        break;

                    case "3":
                        Console.Write("Item Name: ");
                        string name = Console.ReadLine() ?? "";
                        Console.Write("Quantity: ");
                        int.TryParse(Console.ReadLine(), out int qty);
                        Console.Write("Price: ");
                        decimal.TryParse(Console.ReadLine(), out decimal price);
                        Console.WriteLine(service.AddItem(name, qty, price).Message);
                        break;

                    case "4":
                        Console.Write("Item ID to update: ");
                        int.TryParse(Console.ReadLine(), out int upId);
                        Console.Write("New Quantity: ");
                        int.TryParse(Console.ReadLine(), out int newQty);
                        Console.WriteLine(service.UpdateQuantity(upId, newQty).Message);
                        break;

                    case "5":
                        Console.Write("Item ID to delete: ");
                        int.TryParse(Console.ReadLine(), out int delId);
                        Console.WriteLine(service.DeleteItem(delId).Message);
                        break;

                    case "6":
                        TestRunner.RunAllTests();
                        break;

                    default:
                        Console.WriteLine("Invalid option. Enter 1-7.");
                        break;
                }
            }
        }
    }
}