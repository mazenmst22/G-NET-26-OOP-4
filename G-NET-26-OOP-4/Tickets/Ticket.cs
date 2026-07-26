using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_OOP_4.Tickets
{
    

    public class Ticket

    {

        public string MovieName { get; set; }

        public decimal Price { get; set; }

        public int TicketId { get; set; }

        public virtual void PrintTicket()

        {

            Console.WriteLine($"Ticket ID: {TicketId}, Movie Name: {MovieName}, Price: {Price}, Price After Tax: {Price * 1.14m}");

        }

        public void SetPrice(decimal price)

        {

            Price = price;

        }

        public void SetPrice(decimal basePrice, decimal multiplier)

        {

            Price = basePrice * multiplier;

        }
    }
}

