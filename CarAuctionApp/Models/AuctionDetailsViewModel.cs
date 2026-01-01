
    using System.Collections.Generic;

    namespace CarAuctionApp.Models
    {
        public class AuctionDetailsViewModel
        {
            public Item Item { get; set; }          // The auction item
            public List<Buyer> Buyers { get; set; } // List of buyers for the dropdown
        }
    }

