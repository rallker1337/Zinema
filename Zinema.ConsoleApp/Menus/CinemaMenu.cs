using System;
using System.Collections.Generic;
using System.Text;
using Zinema.ConsoleApp.Helpers;
using Zinema.Application.Interfaces;
using Zinema.Application.Services;
using static System.Console;
using Zinema.Domain;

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
                    case "1":
                        DisplaSoloMenu(prompt);
                        break;
                    case "2":
                        //var stringMenu = new StringMenu();
                        break;
                    case "0":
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
            bool soloIsRunning = true;

            do
            {
                MenuHelper.ClearAndPrompt($"Please enter the age of the customer: ");
                var age = ReadLine();

                if (int.TryParse(age, out int ageInt))
                {
                    Customer customer = new Customer(ageInt);
                    var ticketPrice = _cinemaService.GetTicketPrice(customer);
                    MenuHelper.ClearAndPrompt($"The ticket price for a solo ticket is: {ticketPrice}Sek {Environment.NewLine}" +
                        $"1. New customer {Environment.NewLine}" +
                        $"0. Return to Cinema Menu");
                    var soloInput = ReadKey().KeyChar.ToString();

                    switch (soloInput)
                    {
                        case "1":
                            MenuHelper.ClearAndPrompt(prompt);
                            break;
                        case "0":
                            soloIsRunning = false;
                            break;
                    }
                }
                else
                {
                    MenuHelper.ClearAndPrompt("Invalid age input. Please enter a valid number.");
                }
            } while (soloIsRunning);
        }
    }
}
