using G_NET_26_OOP_4.Tickets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_OOP_4
{
    public class Cinema
    {
        public Ticket[] Tickets { get; set; }

        public void PrintAllTickets()
        {
            foreach (var ticket in Tickets)
            {
                ticket.PrintTicket();
            }
        }

        public static void ProcessTicket(Ticket t)
        {
            t.PrintTicket();
        }
    }
}
