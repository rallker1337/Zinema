using System;
using System.Collections.Generic;
using System.Text;
using Zinema.ConsoleApp.Helpers;
using static System.Console;

namespace Zinema.ConsoleApp.Menus
{
    internal class CinemaMenu
    {
        private static string _menuMessage = $"Cinema Menu{Environment.NewLine}" +
            $"1. Solo{Environment.NewLine}" +
            $"2. Party{Environment.NewLine}" +
            $"0. Return to Main Menu";

        private static string _wrongInputMessage = _menuMessage + $"{Environment.NewLine}Invalid option. Please try again.";
        public CinemaMenu()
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
                    break;
                default:
                    MenuHelper.ClearAndPrompt(_wrongInputMessage);
                    break;
            }
        }
    }
}
