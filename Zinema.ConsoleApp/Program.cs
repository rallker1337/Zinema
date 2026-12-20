using Zinema.ConsoleApp.Menus;

namespace Zinema
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StringMenu stringMenu = new StringMenu();
            CinemaMenu cinemaMenu = new CinemaMenu();
            MainMenu mainMenu = new MainMenu(cinemaMenu, stringMenu);
            mainMenu.DisplayMenu();
        }
    }
}
