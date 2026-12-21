using System;
using System.Collections.Generic;
using System.Text;
using Zinema.ConsoleApp.Helpers;
using Zinema.Application.Interfaces;
using static System.Console;

namespace Zinema.ConsoleApp.Menus
{
    internal class MainMenu : IMenu
    {   
        private static readonly string _menuMessage = $"Welcome to Zinema!{Environment.NewLine}" +
            $"1. Cinema Menu{Environment.NewLine}" +
            $"2. String Menu{Environment.NewLine}" +
            $"0. Exit";

        private static readonly string _wrongInputMessage = _menuMessage + $"{Environment.NewLine}Invalid option. Please try again.";
        private readonly IMenu _cinemaMenu;
        private readonly IMenu _stringMenu;

        public MainMenu(IMenu cinemaMenu, IMenu stringMenu)
        {
            _cinemaMenu = cinemaMenu;
            _stringMenu = stringMenu;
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
                    case "1": // Navigate to the Cinema Menu
                        _cinemaMenu.DisplayMenu();
                        break;
                    case "2": // Navigate to the String Menu
                        _stringMenu.DisplayMenu();
                        break;
                    case "0": // Exit the application
                        isRunning = false;
                        break;
                    default: // Handle invalid input
                        prompt = _wrongInputMessage;
                        break;
                }
            }
            while (isRunning);
        }
    }
}
