using System;
using System.Collections.Generic;
using System.Text;
using Zinema.ConsoleApp.Helpers;
using Zinema.Application.Interfaces;
using Zinema.Application.Services;
using Zinema.Domain;
using static System.Console;

namespace Zinema.ConsoleApp.Menus
{
    internal class CinemaMenu : IMenu
    {
        private static string _menuMessage = $"Cinema Menu{Environment.NewLine}" +
            $"1. Solo{Environment.NewLine}" +
            $"2. Party{Environment.NewLine}" +
            $"0. Return to Main Menu";

        private static string _wrongInputMessage = _menuMessage + $"{Environment.NewLine}Invalid option. Please try again.";
        private readonly CinemaService _cinemaService;

        public CinemaMenu(CinemaService cinemaService)
        {
            _cinemaService = cinemaService;
        }

        public void DisplayMenu()
        {
            bool isRunning = true;
            string prompt = _menuMessage;

            do
            {
                MenuHelper.ClearAndPrompt(prompt);

                var input = ReadKey().KeyChar.ToString();
                switch (input)
                {
                    case "1": // Navigate to the Solo Menu
                        DisplaSoloMenu(prompt);
                        break;
                    case "2": // Navigate to the Group Menu
                        DisplayGroupMenu(prompt);
                        break;
                    case "0": // Return to Main Menu
                        isRunning = false;
                        break;
                    default:
                        prompt = _wrongInputMessage;
                        break;
                }
            }
            while (isRunning);
        }

        public void DisplaSoloMenu(string prompt)
        {
            bool isRunning = true;

            do
            {
                MenuHelper.ClearAndPrompt($"Please enter the age of the customer: ");
                var age = ReadLine();

                if (int.TryParse(age, out int ageInt))
                {
                    Customer customer = new Customer(ageInt);
                    var ticketPrice = _cinemaService.GetTicketPrice(customer);
                    MenuHelper.ClearAndPrompt($"The ticket price for a solo ticket is: {ticketPrice} Sek {Environment.NewLine}" +
                        $"1. New customer {Environment.NewLine}" +
                        $"0. Return to Cinema Menu");
                    var soloInput = ReadKey().KeyChar.ToString();

                    switch (soloInput)
                    {
                        case "1": // Run the solo menu again for a new customer
                            MenuHelper.ClearAndPrompt(prompt);
                            break;
                        case "0": // Return to Cinema Menu
                            isRunning = false;
                            break;
                        default:
                            prompt = _wrongInputMessage;
                            break;
                    }
                }
                else
                {
                    MenuHelper.ClearAndPrompt("Invalid age input. Please enter a valid number.");
                }
            } while (isRunning);
        }

        public void DisplayGroupMenu(string prompt)
        {
            string menuPrompt = "Enter group size: ";
            bool isRunning = true;
            List<Customer> customers = new List<Customer>();

            do
            {
                MenuHelper.ClearAndPrompt(menuPrompt);

                var groupSizeInput = ReadLine();

                if (int.TryParse(groupSizeInput, out int groupSize))
                {
                    for (int i = 1; i <= groupSize; i++)
                    {
                        MenuHelper.ClearAndPrompt($"Enter age for customer {i}: ");

                        var ageInput = ReadLine();

                        if (int.TryParse(ageInput, out int ageInt)) // If age is valid, create a new customer and add to the list
                        {
                            Customer customer = new Customer(ageInt);
                            customers.Add(customer);
                        }
                        else
                        {
                            MenuHelper.ClearAndPrompt("Invalid age input. Please enter a valid number.");
                            i--; // Decrement i to repeat this iteration
                        }
                    }

                    var receipt = GetGroupRecept(customers);
                    MenuHelper.ClearAndPrompt(
                        $"{receipt}{Environment.NewLine}Press any key to return to the Cinema Menu...");

                    ReadKey(intercept: true);
                    isRunning = false;
                }
                else
                {
                    menuPrompt = $"Invalid group size input {Environment.NewLine}" +
                        $"Please enter a valid number:";
                    MenuHelper.ClearAndPrompt("Invalid group size input. Please enter a valid number.");
                }
            } while (isRunning);
        }

        public string GetGroupRecept(List<Customer> customers)
        {
            string receipt = "";

            foreach (Customer customer in customers)
            {
                receipt += $"#{customer.Id}. {Environment.NewLine}" +
                    $"Age: {customer.Age} {Environment.NewLine}" +
                    $"Price: {_cinemaService.GetTicketPrice(customer)} Sek {Environment.NewLine}" +
                    $"--------------{Environment.NewLine}";
            }

            return receipt + $"Ticket count: {customers.Count()} {Environment.NewLine}" +
                $"Total Price: {_cinemaService.GetGroupTicketPrice(customers)} Sek {Environment.NewLine}";
        }
    }
}
