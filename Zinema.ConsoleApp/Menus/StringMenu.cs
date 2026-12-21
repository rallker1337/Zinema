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
            $"1. Repeat input 10x {Environment.NewLine}" +
            $"2. Write out every third word of input {Environment.NewLine}" +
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
                    case "1": // Run the WordRepeater method
                        WordRepeater();
                        break;
                    case "2": // Run the ThirdWordWriter method
                        ThirdWordWriter();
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

        public void WordRepeater()
        {
            string prompt = "Write a sentence and press enter: ";
            bool isRunning = true;
            do
            {
                MenuHelper.ClearAndPrompt(prompt);
                string? input = ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    string repeatedInput = string.Empty;

                    for (int i = 1; i <= 10; i++)
                    {
                        repeatedInput += $"{i}. " + input + " ";
                    }

                    WriteLine(repeatedInput);
                    WriteLine("Press any key to return to the menu...");
                    ReadKey();
                    isRunning = false;
                }
                else
                {
                    prompt = $"Input cannot be empty and has to have at least one word. {Environment.NewLine}" +
                        $"Please try again: ";
                }
            }
            while (isRunning);
        }

        public void ThirdWordWriter()
        {
            string prompt = "Write a sentence and press enter: ";
            bool isRunning = true;
            do
            {
                MenuHelper.ClearAndPrompt(prompt);
                var input = ReadLine();

                if (!string.IsNullOrWhiteSpace(input) && input.Split(" ").Length > 0)
                {
                    var words = input.Split(" ");
                    string? thirdWordSentence = "";
                    for (int i = 0; i < words.Length; i += 3)
                    {
                        thirdWordSentence += words[i] + " ";
                    }
                    WriteLine(thirdWordSentence.ToString().Trim());
                    WriteLine("Press any key to return to the menu...");
                    ReadKey();
                    isRunning = false;
                }
                else
                {
                    prompt = "Input cannot be empty. Please try again: ";
                }
            }
            while (isRunning);
        }
    }
}
