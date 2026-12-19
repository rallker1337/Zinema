using System;
using System.Collections.Generic;
using System.Text;
using Zinema.ConsoleApp.Helpers;
using static System.Console;

namespace Zinema.ConsoleApp.Menus
{
    internal class MainMenu
    {
        private readonly bool _isRunning = true;
        private static readonly string _menuMessage = $"Welcome to Zinema!{Environment.NewLine}" +
            $"1. Cinema Menu{Environment.NewLine}" +
            $"2. String Menu{Environment.NewLine}" +
            $"0. Exit";

        private static readonly string _wrongInputMessage = _menuMessage + $"{Environment.NewLine}Invalid option. Please try again.";
        public MainMenu()
        {

            do
            {
                MenuHelper.ClearAndPrompt(_menuMessage);
                var input = ReadKey().KeyChar.ToString();

                switch (input)
                {
                    case "1":
                        var cinemaMenu = new CinemaMenu();
                        break;
                    case "2":
                        var stringMenu = new StringMenu();
                        break;
                    case "0":
                        _isRunning = false;
                        break;
                    default:
                        MenuHelper.ClearAndPrompt(_wrongInputMessage);
                        break;
                }
            }
            while (_isRunning);

        }
    }
}
