using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace FileStream
{
    public class MenuSystem
    {
        static string menuFolder = "Menu Folder";
        static List<(string Dish, double Price)> orderList = new List<(string, double)>();
        static FileSystemWatcher watcher;
        static bool menuChanged = false;

        static void InitializeMenuFolder()
        {
            if (!Directory.Exists(menuFolder))
                Directory.CreateDirectory(menuFolder);

            string[] defaultMenus = { "MainDish.txt", "SideDish.txt", "Beverages.txt", "Dessert.txt", "Appetizers.txt" };

            foreach (string file in defaultMenus)
            {
                string path = Path.Combine(menuFolder, file);

                if (Directory.Exists(path))
                    Directory.Delete(path, true);

                if (!File.Exists(path))
                    File.WriteAllText(path, "");
            }
        }

        static void StartFileWatcher()
        {
            watcher = new FileSystemWatcher(menuFolder, "*.txt");
            watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
            watcher.IncludeSubdirectories = false;

            watcher.Created += (s, e) => menuChanged = true;
            watcher.Deleted += (s, e) => menuChanged = true;
            watcher.Renamed += (s, e) => menuChanged = true;
            watcher.Changed += (s, e) => menuChanged = true;

            watcher.EnableRaisingEvents = true;
        }

        static List<(string Dish, double Price)> ReadMenuFile(string filePath)
        {
            var menuItems = new List<(string, double)>();
            if (!File.Exists(filePath)) return menuItems;

            string[] lines = File.ReadAllLines(filePath);

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(new char[] { '|', ',', '-' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2 && double.TryParse(parts[1].Trim(), out double price))
                {
                    menuItems.Add((parts[0].Trim(), price));
                }
            }

            return menuItems;
        }

        static void DisplayTable(string title, List<(string Dish, double Price)> items)
        {
            Console.WriteLine($"\n=== {title.ToUpper()} ===");
            Console.WriteLine(new string('-', 75));
            Console.WriteLine($"| {"No.",-10} | {"Dish Name",-40} | {"Price",-20} ");
            Console.WriteLine(new string('-', 75));

            if (items.Count == 0)
            {
                Console.WriteLine($"|{" ",-10} |{"(No items found)",-41} |");
            }
            else
            {
                for (int i = 0; i < items.Count; i++)
                {
                    Console.WriteLine($"| {i + 1,-10} | {items[i].Dish,-40} | ₱{items[i].Price,-20} ");
                }
            }

            Console.WriteLine(new string('=', 75));
        }

        static void DisplayOrder()
        {
            Console.Clear();
            Console.WriteLine("=== CURRENT ORDER ===");
            Console.WriteLine(new string('-', 75));
            Console.WriteLine($"| {"Dish Name",-40} | {"Price",-20} ");
            Console.WriteLine(new string('-', 75));

            double total = 0;
            if (orderList.Count == 0)
            {
                Console.WriteLine($"| {"(No items ordered)",-40} |");
            }
            else
            {
                foreach (var item in orderList)
                {
                    Console.WriteLine($"| {item.Dish,-40} | ₱{item.Price,-20} |");
                    total += item.Price;
                }
            }

            Console.WriteLine(new string('=', 75));
            Console.WriteLine($"{"TOTAL:",-42} | ₱{total:F2}");
            Console.WriteLine(new string('=', 75));
        }

        static void OrderFromFile(string categoryName, string filePath)
        {
            Console.Clear();
            var items = ReadMenuFile(filePath);
            DisplayTable(categoryName, items);

            if (items.Count == 0)
            {
                Console.WriteLine("\n(No available items to order)");
                Console.WriteLine("Press any key to return...");
                Console.ReadKey();
                return;
            }

            Console.Write("\nEnter item number to order (0 to go back): ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > items.Count)
            {
                Console.WriteLine("Invalid input. Press any key to return...");
                Console.ReadKey();
                return;
            }

            if (choice == 0) return;

            var selected = items[choice - 1];
            orderList.Add(selected);
            Console.WriteLine($"\nAdded to order: {selected.Dish} - ₱{selected.Price}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        static void Checkout()
        {
            Console.Clear();
            DisplayOrder();

            if (orderList.Count == 0)
            {
                Console.WriteLine("\nNo items to checkout. Press any key to exit...");
                Console.ReadKey();
                return;
            }

            Console.Write("\nConfirm checkout? (Y/N): ");
            string confirm = Console.ReadLine()?.Trim().ToUpper();

            if (confirm == "Y")
            {
                Console.WriteLine("\nOrder confirmed! Thank you for ordering.");
                orderList.Clear();
            }
            else
            {
                Console.WriteLine("\nCheckout cancelled.");
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        static void Main(string[] args)
        {
            InitializeMenuFolder();
            StartFileWatcher();

            while (true)
            {
                Console.Clear();

                if (menuChanged)
                {
                    Console.WriteLine(" Menu updated — refreshing...");
                    Thread.Sleep(800); 
                    menuChanged = false;
                }

                var menuFiles = Directory.GetFiles(menuFolder, "*.txt").ToList();

                if (menuFiles.Count == 0)
                {
                    Console.WriteLine("No menu files found.");
                    Thread.Sleep(2000);
                    continue;
                }

                Console.WriteLine("\n=== MENU SELECTION ===");

                for (int i = 0; i < menuFiles.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {Path.GetFileNameWithoutExtension(menuFiles[i])}");
                }

                Console.WriteLine($"{menuFiles.Count + 1}. View Current Order");
                Console.WriteLine("0. Checkout and Exit");
                Console.Write("Choose an option: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid choice. Press any key...");
                    Console.ReadKey();
                    continue;
                }

                if (choice == 0)
                {
                    Checkout();
                    break;
                }
                else if (choice == menuFiles.Count + 1)
                {
                    DisplayOrder();
                    Console.WriteLine("\nPress any key to return...");
                    Console.ReadKey();
                    continue;
                }
                else if (choice < 1 || choice > menuFiles.Count)
                {
                    Console.WriteLine("Invalid option. Press any key...");
                    Console.ReadKey();
                    continue;
                }

                string selectedFile = menuFiles[choice - 1];
                string categoryName = Path.GetFileNameWithoutExtension(selectedFile);
                OrderFromFile(categoryName, selectedFile);
            }
        }
    }
}
