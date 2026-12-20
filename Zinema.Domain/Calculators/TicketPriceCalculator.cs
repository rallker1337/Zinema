using System;
using System.Collections.Generic;
using System.Text;

namespace Zinema.Domain.Calculators
{
    public class TicketPriceCalculator
    {
        public int CalculateTicketPrice(Customer customer)
        {
            int ticketPrice = 0;

            if (customer.Age < 5)
            {
                ticketPrice = 0; // Free ticket for children under 5
            }
            else if (customer.Age < 20)
            {
                ticketPrice = 80; // Reduced ticket price for children between 5 and 19
            }
            else if (customer.Age < 65)
            {
                ticketPrice = 120; // Full ticket price for adults 20 and over
            }
            else if (customer.Age < 100)
            {
                ticketPrice = 90; // Reduced ticket price for seniors over 65
            }
            else
            {
                ticketPrice = 0; // Free ticket for centenarians
            }

            return ticketPrice;
        }
    }
}
