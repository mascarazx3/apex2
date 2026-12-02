using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.data
{
    public class FoodBooking
    {
        public int FoodBookingID { get; set; }
        public int ClientReferenceID { get; set; }
        [Required]
        public int NumberOfGuests { get; set; }
        public int MenuID { get; set; }
        public Menu Menu { get; set; }
    }
}
