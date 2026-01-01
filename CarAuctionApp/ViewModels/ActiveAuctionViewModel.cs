using CarAuctionApp.Models;

namespace CarAuctionApp.ViewModels
{
    public class ActiveAuctionViewModel
    {
        public List<Item> ActiveItems { get; set; } = new List<Item>();
        public Item SelectedItems { get; set; }
        public List<Buyer> Buyers { get; set; } = new List<Buyer>();
    }

}
