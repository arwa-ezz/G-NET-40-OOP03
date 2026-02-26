using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace session03
{
    public class Ticket
    {
        private static int counter = 0;
        public string MovieName { get; set; }
        private decimal price;
        public int TicketId { get; }

        public Ticket(string _movieName, decimal _price)
        {
            MovieName = _movieName;
            Price = _price;
            TicketId = ++counter;
        }
        public decimal Price
        {
            get => price;
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public override string ToString()
        {
            return $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP ";
        }
        public static int GetTotalTickets()
        {
            return counter;
        }

    }
}
