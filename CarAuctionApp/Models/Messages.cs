using System.ComponentModel.DataAnnotations;

namespace CarAuctionApp.Models
{
    public class Messages
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name  { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Message { get; set; }


    }
}
