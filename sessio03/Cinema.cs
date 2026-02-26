using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace session03
{
    public class Projector
    {
        public void Start()
        {
            Console.WriteLine("Projector started.");
        }

        public void Stop()
        {
            Console.WriteLine("Projector stopped.");
        }
    }
    public class Cinema
    {
        private Ticket[] tickets = new Ticket[20];

        private Projector projector = new Projector();

        public string CinemaName { get; set; }

        public Cinema(string name)
        {
            CinemaName = name;
        }

        public void AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return;
                }
            }
        }

        public void PrintAllTickets()
        {
            Console.WriteLine("=========== All Tickets ===========");

            foreach (var t in tickets)
            {
                if (t != null)
                    Console.WriteLine(t);
            }

            Console.WriteLine();
            Console.WriteLine("=========== Statistics ===========");
            Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");
        }

        public void OpenCinema()
        {
            Console.WriteLine("=========== Cinema Opened ===========");
            projector.Start();
        }

        public void CloseCinema()
        {
            Console.WriteLine("=========== Cinema Closed ===========");
            projector.Stop();
        }
    }
}
