namespace CarAuctionApp.Models
{
    public class SellerItemBids
    {
        public int ItemId { get; set; }
        public string Title { get; set; }
        public string Status { get; set; } // Active / Closed
        public decimal? StartPrice { get; set; }
        public decimal? HighestBidAmount { get; set; }

        // يظهر فقط إذا Closed
        public string WinnerName { get; set; }
        public string WinnerEmail { get; set; }
    }

}
