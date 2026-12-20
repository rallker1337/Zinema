using Zinema.ConsoleApp.Menus;
using Zinema.Application.Services;
using Zinema.Domain.Calculators;

namespace Zinema
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Initialize cinema ticket rules
            TicketPriceCalculator ticketPriceCalculator = new TicketPriceCalculator();

            // Initialize services
            CinemaService cinemaService = new CinemaService(ticketPriceCalculator);

            // Initialize menus
            StringMenu stringMenu = new StringMenu();
            CinemaMenu cinemaMenu = new CinemaMenu(cinemaService);
            MainMenu mainMenu = new MainMenu(cinemaMenu, stringMenu);

            // Display the main menu
            mainMenu.DisplayMenu();
        }
    }
}
