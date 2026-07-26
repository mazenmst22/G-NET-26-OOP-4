using G_NET_26_OOP_4.Tickets;
using System.Net.Sockets;

namespace G_NET_26_OOP_4
{
    public class Program
    {
        public static void Main()
        {

            Cinema cinema = new Cinema();


            StandardTicket standardTicket = new StandardTicket { MovieName = "Movie A", SeatNumber = "A1" };

            VIPTicket vipTicket = new VIPTicket { MovieName = "Movie B", LoungeAccess = true, ServiceFee = 10 };

            IMAXTicket imaxTicket = new IMAXTicket { MovieName = "Movie C", Is3D = true };



            standardTicket.SetPrice(100);

            vipTicket.SetPrice(150);

            imaxTicket.SetPrice(200, 1.2m);



            cinema.Tickets = new Ticket[] { standardTicket, vipTicket, imaxTicket };



            Console.WriteLine("Printing All Tickets:");

            cinema.PrintAllTickets();



            Console.WriteLine("\\nProcessing a Single Ticket:");

            Cinema.ProcessTicket(vipTicket);
        }


    }
}

