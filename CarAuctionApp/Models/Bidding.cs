using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarAuctionApp.Models
{
    public class Bidding
    {
        [Key]
        public int BidId { get; set; }
        // Bid Info
        [Required]
        public decimal BidAmount { get; set; }
        public DateTime BidDate { get; set; }

        // Navigation Properties
        // Foreign Keys
        public int ItemId { get; set; }
        [ForeignKey("ItemId")]
        public Item Item { get; set; }
        public int BuyerId { get; set; }
        [ForeignKey("BuyerId")]
        public Buyer Buyer { get; set; }
    }
}
