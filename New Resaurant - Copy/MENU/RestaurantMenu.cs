

// namespace RestaurantApp.Menu
// {
//     public class RestaurantMenu
//     {
//         private readonly UserManager _userManager = new UserManager();
//         private readonly FoodManager _foodManager = new FoodManager();
//         private readonly OrderManager _orderManager = new OrderManager();

//         public void Start()
//         {
//             while (true)
//             {
//                 ShowMainMenu();
//             }
//         }

//         private void ShowMainMenu()
//         {
//             Console.Clear();
//             Console.WriteLine("=== RESTAURANT ORDER SYSTEM ===");
//             Console.WriteLine("1. Sign Up");
//             Console.WriteLine("2. Login");
//             Console.WriteLine("3. Exit");
//             Console.Write("Choose option: ");

//             switch (GetIntInput())
//             {
//                 case 1: ShowSignUp(); break;
//                 case 2: ShowLogin(); break;
//                 case 3: Environment.Exit(0); break;
//                 default: ShowError("Invalid option"); break;
//             }
//         }

//         private void ShowSignUp()
//         {
//             Console.Clear();
//             Console.WriteLine("=== SIGN UP ===");

//             Console.Write("Username: ");
//             string username = Console.ReadLine();

//             Console.Write("Password: ");
//             string password = Console.ReadLine();

//             try
//             {
//                 _userManager.SignUp(username, password);
//                 ShowSuccess("Account created! Please login");
//             }
//             catch (Exception ex)
//             {
//                 ShowError(ex.Message);
//             }
//         }

//         private void ShowLogin()
//         {
//             Console.Clear();
//             Console.WriteLine("=== LOGIN ===");

//             Console.Write("Username: ");
//             string username = Console.ReadLine();

//             Console.Write("Password: ");
//             string password = Console.ReadLine();

//             if (_userManager.Login(username, password))
//             {
//                 ShowSuccess($"Welcome {username}!");
//                 ShowUserMenu();
//             }
//             else
//             {
//                 ShowError("Invalid credentials");
//             }
//         }

//         private void ShowUserMenu()
//         {
//             while (_userManager.CurrentUser != null)
//             {
//                 Console.Clear();
//                 Console.WriteLine($"=== USER MENU ===");
//                 Console.WriteLine($"User: {_userManager.CurrentUser.Username}");
//                 Console.WriteLine("1. View Menu");
//                 Console.WriteLine("2. Place Order");
//                 Console.WriteLine("3. Deposit Funds");
//                 Console.WriteLine("4. Check Balance");
//                 Console.WriteLine("5. Order History");
//                 Console.WriteLine("6. Logout");
//                 Console.Write("Choose option: ");

//                 switch (GetIntInput())
//                 {
//                     case 1: ShowFoodMenu(); break;
//                     case 2: PlaceOrder(); break;
//                     case 3: DepositFunds(); break;
//                     case 4: CheckBalance(); break;
//                     case 5: ShowOrderHistory(); break;
//                     case 6:
//                         _userManager.Logout();
//                         Console.WriteLine("Logged out successfully!");
//                         WaitForInput();
//                         return;
//                     default: ShowError("Invalid option"); break;
//                 }
//             }
//         }

//         private void ShowFoodMenu()
//         {
//             Console.Clear();
//             Console.WriteLine("=== OUR MENU ===");
//             foreach (var item in _foodManager.Menu)
//             {
//                 Console.WriteLine($"{item.Id}. {item.Name} - ${item.Price}");
//             }
//             WaitForInput();
//         }

//         private void PlaceOrder()
//         {
//             try
//             {
//                 Console.Clear();
//                 ShowFoodMenu();

//                 Console.Write("\nEnter food ID: ");
//                 int foodId = GetIntInput();

//                 Food selected = _foodManager.GetFoodById(foodId);
//                 if (selected == null) throw new Exception("Invalid food selection");

//                 Console.Write($"Confirm {selected.Name} for ${selected.Price}? (Y/N): ");
//                 if (Console.ReadLine().ToUpper() != "Y") return;

//                 Order newOrder = _orderManager.CreateOrder(selected);
//                 _orderManager.ProcessOrder(_userManager.CurrentUser, newOrder);

//                 ShowSuccess($"Order placed! Remaining balance: ${_userManager.CurrentUser.Balance}");
//             }
//             catch (Exception ex)
//             {
//                 ShowError(ex.Message);
//             }
//             WaitForInput();
//         }

//         private void DepositFunds()
//         {
//             Console.Clear();
//             Console.WriteLine("=== DEPOSIT FUNDS ===");
//             Console.Write("Amount: $");

//             try
//             {
//                 decimal amount = GetDecimalInput();
//                 _userManager.Deposit(amount);
//                 ShowSuccess($"New balance: ${_userManager.CurrentUser.Balance}");
//             }
//             catch (Exception ex)
//             {
//                 ShowError(ex.Message);
//             }
//             WaitForInput();
//         }

//         private void CheckBalance()
//         {
//             Console.Clear();
//             Console.WriteLine("=== ACCOUNT BALANCE ===");
//             Console.WriteLine($"Current balance: ${_userManager.CurrentUser.Balance}");
//             WaitForInput();
//         }

//         private void ShowOrderHistory()
//         {
//             Console.Clear();
//             Console.WriteLine("=== ORDER HISTORY ===");

//             if (_userManager.CurrentUser.OrderHistory.Count == 0)
//             {
//                 Console.WriteLine("No orders yet!");
//             }
//             else
//             {
//                 foreach (var order in _userManager.CurrentUser.OrderHistory)
//                 {
//                     Console.WriteLine($"{order.OrderTime:g}: {order.FoodItem.Name} - ${order.FoodItem.Price}");
//                 }
//             }
//             WaitForInput();
//         }

        
//         private int GetIntInput()
//         {
//             int value;
//             while (!int.TryParse(Console.ReadLine(), out value))
//                 ShowError("Invalid number! Try again: ");
//             return value;
//         }

//         private decimal GetDecimalInput()
//         {
//             decimal value;
//             while (!decimal.TryParse(Console.ReadLine(), out value) || value <= 0)
//                 ShowError("Invalid amount! Must be positive: ");
//             return value;
//         }

//         private void ShowError(string message)
//         {
//             Console.ForegroundColor = ConsoleColor.Red;
//             Console.WriteLine($"\nError: {message}");
//             Console.ResetColor();
//         }

//         private void ShowSuccess(string message)
//         {
//             Console.ForegroundColor = ConsoleColor.Green;
//             Console.WriteLine($"\n{message}");
//             Console.ResetColor();
//         }

//         private void WaitForInput()
//         {
//             Console.WriteLine("\nPress any key to continue...");
//             Console.ReadKey();
//         }
//     }
//     }
#pragma warning disable CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8604 // Possible null reference argument.
#pragma warning disable CS8618 // Non-nullable property is uninitialized.

using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantApp.Menu
{
    public class RestaurantMenu
    {
        private readonly UserManager _userManager = new UserManager();
        private readonly FoodManager _foodManager = new FoodManager();
        private readonly OrderManager _orderManager = new OrderManager();

        public void Start()
        {
            while (true)
            {
                ShowMainMenu();
            }
        }

        private void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("=== RESTAURANT ORDER SYSTEM ===");
            Console.WriteLine("1. Sign Up");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Exit");
            Console.Write("Choose option: ");

            switch (GetIntInput())
            {
                case 1: ShowSignUp(); break;
                case 2: ShowLogin(); break;
                case 3: Environment.Exit(0); break;
                default: ShowError("Invalid option"); break;
            }
        }

        private void ShowSignUp()
        {
            Console.Clear();
            Console.WriteLine("=== SIGN UP ===");

            Console.Write("Username: ");
            string username = Console.ReadLine() ?? "";
            Console.Write("Password: ");
            string password = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Username and password cannot be empty!");
                WaitForInput();
                return;
            }

            try
            {
                _userManager.SignUp(username, password);
                ShowSuccess("Account created! Please login");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
            WaitForInput();
        }

        private void ShowLogin()
        {
            Console.Clear();
            Console.WriteLine("=== LOGIN ===");

            Console.Write("Username: ");
            string username = Console.ReadLine() ?? "";
            Console.Write("Password: ");
            string password = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Username and password cannot be empty!");
                WaitForInput();
                return;
            }

            if (_userManager.Login(username, password))
            {
                var currentUser = _userManager.CurrentUser!;  // using null-forgiveness here
                ShowSuccess($"Welcome {currentUser.Username}!");
                WaitForInput();
                ShowUserMenu();
            }
            else
            {
                ShowError("Invalid credentials");
                WaitForInput();
            }
        }

        private void ShowUserMenu()
        {
            while (_userManager.CurrentUser != null)
            {
                var currentUser = _userManager.CurrentUser!; // capture non-null user
                Console.Clear();
                Console.WriteLine("=== USER MENU ===");
                Console.WriteLine($"User: {currentUser.Username}");
                Console.WriteLine("1. View Menu");
                Console.WriteLine("2. Place Order");
                Console.WriteLine("3. Deposit Funds");
                Console.WriteLine("4. Check Balance");
                Console.WriteLine("5. Order History");
                Console.WriteLine("6. Logout");
                Console.Write("Choose option: ");

                switch (GetIntInput())
                {
                    case 1:
                        ShowFoodMenu();
                        break;
                    case 2:
                        PlaceOrder();
                        break;
                    case 3:
                        DepositFunds();
                        break;
                    case 4:
                        CheckBalance();
                        break;
                    case 5:
                        ShowOrderHistory();
                        break;
                    case 6:
                        _userManager.Logout();
                        Console.WriteLine("Logged out successfully!");
                        WaitForInput();
                        return;
                    default:
                        ShowError("Invalid option");
                        break;
                }
            }
        }

        private void ShowFoodMenu()
        {
            Console.Clear();
            Console.WriteLine("=== OUR MENU ===");
            foreach (var item in _foodManager.Menu)
            {
                Console.WriteLine($"{item.Id}. {item.Name} - ${item.Price}");
            }
            WaitForInput();
        }

        private void PlaceOrder()
        {
            try
            {
                Console.Clear();
                ShowFoodMenu();

                Console.Write("\nEnter food ID: ");
                int foodId = GetIntInput();

                Food? selected = _foodManager.GetFoodById(foodId);
                if (selected == null)
                    throw new Exception("Invalid food selection");

                Console.Write($"Confirm {selected.Name} for ${selected.Price}? (Y/N): ");
                string confirmation = Console.ReadLine() ?? "";
                if (confirmation.ToUpper() != "Y")
                    return;

                Order newOrder = _orderManager.CreateOrder(selected);
                _orderManager.ProcessOrder(_userManager.CurrentUser!, newOrder);

                ShowSuccess($"Order placed! Remaining balance: ${_userManager.CurrentUser!.Balance}");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
            WaitForInput();
        }

        private void DepositFunds()
        {
            Console.Clear();
            Console.WriteLine("=== DEPOSIT FUNDS ===");
            Console.Write("Amount: $");

            try
            {
                decimal amount = GetDecimalInput();
                _userManager.Deposit(amount);
                ShowSuccess($"New balance: ${_userManager.CurrentUser!.Balance}");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
            WaitForInput();
        }

        private void CheckBalance()
        {
            Console.Clear();
            Console.WriteLine("=== ACCOUNT BALANCE ===");
            var currentUser = _userManager.CurrentUser!;
            Console.WriteLine($"Current balance: ${currentUser.Balance}");
            WaitForInput();
        }

        private void ShowOrderHistory()
        {
            Console.Clear();
            Console.WriteLine("=== ORDER HISTORY ===");
            var currentUser = _userManager.CurrentUser!;
            if (currentUser.OrderHistory.Count == 0)
            {
                Console.WriteLine("No orders yet!");
            }
            else
            {
                foreach (var order in currentUser.OrderHistory)
                {
                    Console.WriteLine($"{order.OrderTime:g}: {order.FoodItem.Name} - ${order.FoodItem.Price}");
                }
            }
            WaitForInput();
        }

        private int GetIntInput()
        {
            int value;
            string input = Console.ReadLine() ?? "";
            while (!int.TryParse(input, out value))
            {
                ShowError("Invalid number! Try again: ");
                input = Console.ReadLine() ?? "";
            }
            return value;
        }

        private decimal GetDecimalInput()
        {
            decimal value;
            string input = Console.ReadLine() ?? "";
            while (!decimal.TryParse(input, out value) || value <= 0)
            {
                ShowError("Invalid amount! Must be positive: ");
                input = Console.ReadLine() ?? "";
            }
            return value;
        }

        private void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nError: {message}");
            Console.ResetColor();
        }

        private void ShowSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n{message}");
            Console.ResetColor();
        }

        private void WaitForInput()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }

    // --- Stub Implementations for Dependencies ---

    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public decimal Balance { get; set; }
        public List<Order> OrderHistory { get; set; }

        public User(string username, string password)
        {
            Username = username;
            Password = password;
            Balance = 0;
            OrderHistory = new List<Order>();
        }
    }

    public class UserManager
    {
        private readonly Dictionary<string, User> _users = new Dictionary<string, User>();
        public User? CurrentUser { get; private set; }

        public void SignUp(string username, string password)
        {
            if (_users.ContainsKey(username))
                throw new Exception("User already exists");
            User newUser = new User(username, password);
            _users.Add(username, newUser);
        }

        public bool Login(string username, string password)
        {
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            if (_users.TryGetValue(username, out User user) && user.Password == password)
            {
                CurrentUser = user;
                return true;
            }
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
            return false;
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        public void Deposit(decimal amount)
        {
            if (CurrentUser == null)
                throw new Exception("User not logged in");
            CurrentUser.Balance += amount;
        }
    }

    public class Food
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!; // Now initialized for nullability.
        public decimal Price { get; set; }
    }

    public class FoodManager
    {
        public List<Food> Menu { get; private set; }

        public FoodManager()
        {
            // Populate the menu with some sample food items.
            Menu = new List<Food>
            {
                new Food { Id = 1, Name = "Burger", Price = 5.99m },
                new Food { Id = 2, Name = "Pizza", Price = 8.99m },
                new Food { Id = 3, Name = "Salad", Price = 4.99m }
            };
        }

        public Food? GetFoodById(int id)
        {
            return Menu.FirstOrDefault(item => item.Id == id);
        }
    }

    public class Order
    {
        public Food FoodItem { get; set; } = default!; // Now initialized to prevent warnings.
        public DateTime OrderTime { get; set; }
    }

    public class OrderManager
    {
        public Order CreateOrder(Food food)
        {
            return new Order
            {
                FoodItem = food,
                OrderTime = DateTime.Now
            };
        }

        public void ProcessOrder(User user, Order order)
        {
            if (user.Balance < order.FoodItem.Price)
                throw new Exception("Insufficient funds");
            user.Balance -= order.FoodItem.Price;
            user.OrderHistory.Add(order);
        }
    }

}
#pragma warning restore CS8602
#pragma warning restore CS8604
#pragma warning restore CS8618

