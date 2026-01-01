using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CarAuctionApp.Models
{
    public class Seller
    {
        public int SellerId { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
    }

}
