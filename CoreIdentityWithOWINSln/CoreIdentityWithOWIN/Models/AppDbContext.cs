using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreIdentityWithOWIN.Models
{
   

    public class Airline
    {
        public int AirlineId { get; set; }
        public string AirlineName { get; set; } = null!;

        public virtual ICollection<FlightInfo> FlightInfos { get; set; } = new List<FlightInfo>();
    }

    public class FlightInfo
    {
        public int FlightInfoId { get; set; }
        public string FlightNumber { get; set; } = null!;
        public string ClassName { get; set; } = null!;
        public int AirlineId { get; set; }
        public virtual Airline Airline { get; set; } = null!;
        public virtual ICollection<TransitRouteFlight> TransitRouteFlights { get; set; } = new List<TransitRouteFlight>();
    }

    public class FlightReservation
    {
        public int FlightReservationId { get; set; }
        public string PassengerName { get; set; } = null!;
        public string PassportNumber { get; set; } = null!;

        [Display(Name = "Booking Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime BookingDate { get; set; } = DateTime.Now;

        public string MobileNo { get; set; } = null!;
        public bool IsPaid { get; set; }
        public string? ImageUrl { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Ticket Fare")]
        public decimal FlightFare { get; set; }

        public virtual ICollection<TransitRouteFlight> TransitRouteFlights { get; set; } = new List<TransitRouteFlight>();
    }

    public class TransitRouteFlight
    {
        public int TransitRouteFlightId { get; set; }
        public int FlightInfoId { get; set; }
        public virtual FlightInfo FlightInfo { get; set; } = null!;
        public string DepartureCity { get; set; } = null!;
        public string ArrivalCity { get; set; } = null!;
        public int FlightDuration { get; set; }
        public decimal RouteFare { get; set; }
        public int FlightReservationId { get; set; }
        public virtual FlightReservation FlightReservation { get; set; } = null!;
    }



    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public virtual DbSet<Airline> Airlines { get; set; }
        public virtual DbSet<FlightInfo> FlightInfos { get; set; }
        public virtual DbSet<FlightReservation> FlightReservations { get; set; }
        public virtual DbSet<TransitRouteFlight> TransitRouteFlights { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<FlightReservation>(entity =>
            {
                entity.Property(e => e.FlightFare).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<TransitRouteFlight>(entity =>
            {
                entity.Property(e => e.RouteFare).HasColumnType("decimal(18,2)");
            });

           
            modelBuilder.Seed();
        }
    }

    

    public static class ModelBuilderExtensions
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Airline>().HasData(
                new Airline { AirlineId = 1, AirlineName = "Emirates" },
                new Airline { AirlineId = 2, AirlineName = "Biman Bangladesh" },
                new Airline { AirlineId = 3, AirlineName = "Qatar Airways" }
            );

            modelBuilder.Entity<FlightInfo>().HasData(
                new FlightInfo { FlightInfoId = 1, FlightNumber = "EK-585", ClassName = "Economy", AirlineId = 1 },
                new FlightInfo { FlightInfoId = 2, FlightNumber = "EK-585", ClassName = "Business", AirlineId = 1 },
                new FlightInfo { FlightInfoId = 3, FlightNumber = "BG-021", ClassName = "Economy", AirlineId = 2 },
                new FlightInfo { FlightInfoId = 4, FlightNumber = "QR-641", ClassName = "First Class", AirlineId = 3 }
            );
        }
    }
}