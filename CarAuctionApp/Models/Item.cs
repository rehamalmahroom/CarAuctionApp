using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarAuctionApp.Models
{
    public class Item
    {
        [Key]
        public int ItemId { get; set; }
        // Basic Info
        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        [Required]
        public decimal StartPrice { get; set; }

        // Auction Dates
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }

        // Status (Pending, Active, Sold, Closed)
        public string Status { get; set; }

        // Image
        public string? ImageUrl { get; set; }

        // Foreign Keys
        public int SellerId { get; set; }
        [ForeignKey ("SellerId")]
        public Seller? Seller { get; set; }
        public List<Bidding>? Bids { get; set; }
    }
}
