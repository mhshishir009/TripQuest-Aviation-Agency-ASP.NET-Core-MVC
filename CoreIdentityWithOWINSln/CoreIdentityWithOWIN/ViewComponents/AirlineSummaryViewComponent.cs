using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoreIdentityWithOWIN.Models;

namespace CoreIdentityWithOWIN.ViewComponents
{
    public class AirlineSummaryViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public AirlineSummaryViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
  
            var reservations = await _context.FlightReservations
                .Include(r => r.TransitRouteFlights)
                    .ThenInclude(tr => tr.FlightInfo)
                        .ThenInclude(fi => fi.Airline)
                .ToListAsync();

   
            var summary = reservations
                .SelectMany(r => r.TransitRouteFlights.Select(tr => new
                {
                  
                    Fare = tr.RouteFare,
                    Airline = tr.FlightInfo?.Airline
                }))
                .Where(x => x.Airline != null)
                .GroupBy(x => new { x.Airline!.AirlineId, x.Airline.AirlineName })
                .Select(g => new AirlineSummaryModel
                {
                    AirlineId = g.Key.AirlineId,
                    AirlineName = g.Key.AirlineName,
                    Count = g.Count(),
                    TicketFareCollection = g.Sum(x => x.Fare)
                })
                .OrderBy(x => x.AirlineName)
                .ToList();

            return View(summary);
        }
    }
}