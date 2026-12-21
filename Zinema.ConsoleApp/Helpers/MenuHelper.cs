using System;
using System.Collections.Generic;
using System.Text;
using static System.Console;

namespace Zinema.ConsoleApp.Helpers
{
    internal class MenuHelper
    {
        // Clears the console and displays a prompt message
        public static void ClearAndPrompt(string message)
        {
            Clear();
            WriteLine(message);
        }
    }
}
