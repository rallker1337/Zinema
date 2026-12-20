using System;
using System.Collections.Generic;
using System.Text;
using Zinema.ConsoleApp.Helpers;
using Zinema.Application.Interfaces;
using static System.Console;

namespace Zinema.ConsoleApp.Menus
{
    internal class StringMenu : IMenu
    {
        private static string _menuMessage = $"String Menu{Environment.NewLine}" +
            $"1. Repeat input{Environment.NewLine}" +
            $"2. Third word{Environment.NewLine}" +
            $"0. Return to Main Menu";

        private static string _wrongInputMessage = _menuMessage + $"{Environment.NewLine}Invalid option. Please try again.";
        public StringMenu()
        {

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
                        //var cinemaMenu = new CinemaMenu();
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
    }
}
