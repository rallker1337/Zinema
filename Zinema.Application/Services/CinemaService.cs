using System;
using System.Collections.Generic;
using System.Text;
using Zinema.Domain;
using Zinema.Domain.Calculators;

namespace Zinema.Application.Services
{
    public class CinemaService
    {
        public readonly TicketPriceCalculator _ticketPriceCalculator;
        public CinemaService(TicketPriceCalculator ticketPriceCalculator)
        {
            _ticketPriceCalculator = ticketPriceCalculator;
        }

        public int GetTicketPrice(Customer customer)
        {
            return _ticketPriceCalculator.CalculateTicketPrice(customer);
        }

        public int GetGroupTicketPrice(List<Customer> customers)
        {
            int totalPrice = 0;

            foreach (var customer in customers)
            {
                totalPrice += GetTicketPrice(customer);
            }

            return totalPrice;
        }
    }
}
