using Microsoft.AspNetCore.Identity;

namespace CarAuctionApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string Address { get; set; }
        public string UserType { get; set; } // Buyer / Seller
    }
}
