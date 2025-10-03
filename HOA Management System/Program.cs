using System;
using System.Collections.Generic;
using System.Linq;

namespace HOA_Management_System
{
    
    enum MenuOption
    {
        AddHousehold = 1,
        ViewAllHouseholds,
        SearchHouseholdByNumber,
        DisplayTotalHouseholds,
        DisplayTotalResidents,
        Exit
    }

    
    class Household
    {
        public string HouseNumber { get; set; }
        public string OwnerName { get; set; }
        public int NumberOfResidents { get; set; }
        public string ContactNumber { get; set; }

        public Household(string houseNumber, string ownerName, int numberOfResidents, string contactNumber)
        {
            HouseNumber = houseNumber;
            OwnerName = ownerName;
            NumberOfResidents = numberOfResidents;
            ContactNumber = contactNumber;
        }

        public override string ToString()
        {
            return $"House Number: {HouseNumber}\nOwner: {OwnerName}\nResidents: {NumberOfResidents}\nContact: {ContactNumber}\n";
        }
    }

    class Program
    {
        
        static List<Household> households = new List<Household>();

        static void Main(string[] args)
        {
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n===== Homeowners Association Management System =====");
                Console.WriteLine("1. Add New Household");
                Console.WriteLine("2. View All Households");
                Console.WriteLine("3. Search Household by House Number");
                Console.WriteLine("4. Display Total Number of Households");
                Console.WriteLine("5. Display Total Number of Residents");
                Console.WriteLine("6. Exit");
                Console.Write("Enter your choice: ");

                string choiceInput = Console.ReadLine();
                if (int.TryParse(choiceInput, out int choice) && Enum.IsDefined(typeof(MenuOption), choice))
                {
                    MenuOption option = (MenuOption)choice;

                    switch (option)
                    {
                        case MenuOption.AddHousehold:
                            AddHousehold();
                            break;
                        case MenuOption.ViewAllHouseholds:
                            ViewAllHouseholds();
                            break;
                        case MenuOption.SearchHouseholdByNumber:
                            SearchHouseholdByNumber();
                            break;
                        case MenuOption.DisplayTotalHouseholds:
                            DisplayTotalHouseholds();
                            break;
                        case MenuOption.DisplayTotalResidents:
                            DisplayTotalResidents();
                            break;
                        case MenuOption.Exit:
                            exit = true;
                            Console.WriteLine("Exiting program... Goodbye!");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please enter a valid option (1-6).");
                }
            }
        }

        
        static void AddHousehold()
        {
            Console.Write("Enter House Number: ");
            string houseNumber = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(houseNumber))
            {
                Console.WriteLine("House Number cannot be empty!");
                return;
            }

            
            if (households.Any(h => h.HouseNumber.Equals(houseNumber)))
            {
                Console.WriteLine("House Number already exists! Please enter a unique house number.");
                return;
            }

            Console.Write("Enter Owner Name: ");
            string ownerName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ownerName))
            {
                Console.WriteLine("Owner Name cannot be empty!");
                return;
            }

            Console.Write("Enter Number of Residents: ");
            if (!int.TryParse(Console.ReadLine(), out int residents) || residents < 1)
            {
                Console.WriteLine("Invalid number of residents. Must be at least 1.");
                return;
            }

            Console.Write("Enter Contact Number: ");
            string contactNumber = Console.ReadLine();

            
            if (string.IsNullOrWhiteSpace(contactNumber) ||
                !contactNumber.All(char.IsDigit) ||
                contactNumber.Length < 9 || contactNumber.Length > 11)
            {
                Console.WriteLine("Invalid contact number. Must be 7–11 digits and numeric only.");
                return;
            }

            households.Add(new Household(houseNumber, ownerName, residents, contactNumber));
            Console.WriteLine("Household added successfully!");
        }



        
        static void ViewAllHouseholds()
        {
            if (households.Count == 0)
            {
                Console.WriteLine("No households registered yet.");
                return;
            }

            Console.WriteLine("\n=== List of Households ===");
            foreach (var household in households)
            {
                Console.WriteLine(household);
            }
        }

        
        static void SearchHouseholdByNumber()
        {
            Console.Write("Enter House Number to Search: ");
            string searchNumber = Console.ReadLine();

            var household = households.FirstOrDefault(h => h.HouseNumber.Equals(searchNumber, StringComparison.OrdinalIgnoreCase));

            if (household != null)
            {
                Console.WriteLine("\n=== Household Found ===");
                Console.WriteLine(household);
            }
            else
            {
                Console.WriteLine("Household not found.");
            }
        }

        
        static void DisplayTotalHouseholds()
        {
            Console.WriteLine($"Total Number of Households: {households.Count}");
        }

        
        static void DisplayTotalResidents()
        {
            int totalResidents = households.Sum(h => h.NumberOfResidents);
            Console.WriteLine($"Total Number of Residents: {totalResidents}");
        }
    }
}
