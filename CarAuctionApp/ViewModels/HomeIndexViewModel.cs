using CarAuctionApp.Models;
using System.Collections.Generic;

namespace CarAuctionApp.ViewModels
{
    public class HomeIndexViewModel
    {
        public List<Item> ActiveItems { get; set; } = new List<Item>();
        public List<Item> UpcomingItems { get; set; } = new List<Item>();
        public List<Item> ClosedItems { get; set; } = new List<Item>();
        public Item HotItem { get; set; } 


    }
}
