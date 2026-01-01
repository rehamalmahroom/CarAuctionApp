namespace CarAuctionApp.Models
{
    public class BuyerWinningBid
    {
        public int ItemId { get; set; }
        public string ItemTitle { get; set; }
        public decimal WinningBidAmount { get; set; }
        public DateTime EndDate { get; set; }

        public string SellerName { get; set; }
        public string SellerEmail { get; set; }
    }
}
