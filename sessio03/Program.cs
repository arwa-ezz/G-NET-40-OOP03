using sessio03;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01
            #region Q01
            //a) composition
            //b) association
            //c) Inheritance
            //d) aggregation
            //e) dependency
            #endregion

            #region Q02
            //a) if a child class in a different assembly yes it can access the protected members of the parent class
            // if  object instance from outside the assembly it can't access the protected members of the parent class

            //b)

            //c) sealed class is a class that cannot be inherited It is used to prevent other classes from inheriting from it

            // d) Yes you can create an object from a sealed class using new because sealing a class only prevents it from being inherited but does not prevent it from creating instances of it.

            #endregion
            #endregion


            #region Part02
            Cinema cinema = new Cinema("Cairo Cinema");

            cinema.OpenCinema();
            Console.WriteLine();

            Ticket t1 = new StandardTicket("Inception", 120m, "A-5");
            Ticket t2 = new VIPTicket("Avengers", 200m, true);
            Ticket t3 = new IMAXTicket("Dune", 180m, false);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            Console.WriteLine();
            Console.WriteLine("Booking Ref 1: BK-1");
            Console.WriteLine("Booking Ref 2: BK-2");
            Console.WriteLine();


            cinema.CloseCinema();
            #endregion

        }


    }
}
