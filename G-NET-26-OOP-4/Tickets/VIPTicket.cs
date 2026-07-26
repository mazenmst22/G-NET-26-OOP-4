using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_OOP_4.Tickets
{
    public class VIPTicket : Ticket

    {
        public bool LoungeAccess { get; set; }

        public decimal ServiceFee { get; set; }

        public override void PrintTicket()

        {

            base.PrintTicket();

            Console.WriteLine($"Lounge Access: {LoungeAccess}, Service Fee: {ServiceFee}");

        }

    }
}
