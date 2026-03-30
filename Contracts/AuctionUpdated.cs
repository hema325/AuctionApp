using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace Contracts
{
    public class AuctionUpdated
    {
        public string Id { get; set; }
        public int ReservePrice { get; set; }
        public DateTime AuctionEnd { get; set; }
        public string Status { get; set; }

        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string Color { get; set; }
        public int Mileage { get; set; }
        public string ImageUrl { get; set; }
    }
}
