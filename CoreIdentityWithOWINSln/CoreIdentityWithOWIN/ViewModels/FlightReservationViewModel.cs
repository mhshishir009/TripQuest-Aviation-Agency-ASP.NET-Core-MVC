using CoreIdentityWithOWIN.Models;
using System.ComponentModel.DataAnnotations;

namespace CoreIdentityWithOWIN.ViewModels
{
    public class FlightReservationViewModel
    {
        public int FlightReservationId { get; set; }

        [Required(ErrorMessage = "Passenger name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 to 100 characters")]
        [Display(Name = "Passenger Name")]
        public string PassengerName { get; set; } = null!;

        [Required(ErrorMessage = "Passport number is required")]
        [StringLength(20, MinimumLength = 6, ErrorMessage = "Passport must be between 6 to 20 characters")]
        [Display(Name = "Passport Number")]
        public string PassportNumber { get; set; } = null!;

        [Display(Name = "Booking Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime BookingDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Mobile number is required")]
        [RegularExpression(@"^(?:\+8801|01)[3-9]\d{8}$", ErrorMessage = "Enter valid Bangladeshi mobile number")]
        [Display(Name = "Mobile Number")]
        public string MobileNo { get; set; } = null!;

        [Display(Name = "Payment Status")]
        public bool IsPaid { get; set; }

        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "Flight fare is required")]
        [Range(1000, 1000000, ErrorMessage = "Fare must be between 1000 to 1000000")]
        [Display(Name = "Ticket Fare")]
        public decimal FlightFare { get; set; }

        [Display(Name = "Profile Image")]
        public IFormFile? ProfileFile { get; set; }

        public List<FlightInfo> AvailableFlights { get; set; } = new List<FlightInfo>();
        public List<Airline> Airlines { get; set; } = new List<Airline>();

        public List<TransitRouteFlight>? TransitRouteFlights { get; set; } = new List<TransitRouteFlight>();

        [Required(ErrorMessage = "Airline must be selected")]
        public int AirlineId { get; set; }

        [Required(ErrorMessage = "Flight must be selected")]
        public int FlightInfoId { get; set; }
    }
}