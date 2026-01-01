namespace CarAuctionApp.Models
{
    public class BuyerAuctionTracking
    {
        public int ItemId { get; set; }
        public string ItemTitle { get; set; }

        public decimal YourLastBid { get; set; }
        public decimal HighestBid { get; set; }

        public string Status { get; set; } // Active / Closed

        public DateTime EndDate { get; set; }

        public bool IsLeading { get; set; } // هل المشتري أعلى مزايد؟
    }
}
