using CoreIdentityWithOWIN.Models;
using Microsoft.EntityFrameworkCore;

namespace CoreIdentityWithOWIN.Repositories
{
    public class FlightReservationRepository:IFlightReservationRepository
    {
        private readonly AppDbContext _appDbContext;

        public FlightReservationRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IEnumerable<FlightReservation>> GetReservationsAsync(string? searchTerm = null, string? sortOrder = null, bool? isPaid = null)
        {
            var query = _appDbContext.FlightReservations
        .Include(r => r.TransitRouteFlights)
            .ThenInclude(tr => tr.FlightInfo)
                .ThenInclude(fi => fi.Airline)
        .AsQueryable();

            
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(r => r.TransitRouteFlights
                    .Any(tr => tr.FlightInfo != null &&
                               tr.FlightInfo.Airline != null &&
                               tr.FlightInfo.Airline.AirlineName.Contains(searchTerm)));
            }

            if (isPaid.HasValue)
            {
                query = query.Where(r => r.IsPaid == isPaid.Value);
            }


            query = sortOrder switch
            {
                "name_desc" => query.OrderByDescending(r => r.PassengerName),
                "fare_asc" => query.OrderBy(r => r.FlightFare),
                "fare_desc" => query.OrderByDescending(r => r.FlightFare),
                _ => query.OrderBy(r => r.PassengerName), 
            };

            return await query.ToListAsync();

            return await query.ToListAsync();
        }

        public async Task<FlightReservation?> GetReservationByIdAsync(int id)
        {
            return await _appDbContext.FlightReservations
                .Include(r => r.TransitRouteFlights)
                .ThenInclude(f => f.FlightInfo)
                .FirstOrDefaultAsync(r => r.FlightReservationId == id);
        }

        public async Task<FlightReservation> AddReservationAsync(FlightReservation reservation)
        {
            _appDbContext.FlightReservations.Add(reservation);
            await _appDbContext.SaveChangesAsync();
            return reservation;
        }

        public async Task<FlightReservation> UpdateReservationAsync(FlightReservation reservation)
        {
            _appDbContext.Entry(reservation).State = EntityState.Modified;
            await _appDbContext.SaveChangesAsync();
            return reservation;
        }

        public async Task<FlightReservation> DeleteReservationAsync(int id)
        {
            var reservation = await GetReservationByIdAsync(id);
            if (reservation != null)
            {
                _appDbContext.FlightReservations.Remove(reservation);
                await _appDbContext.SaveChangesAsync();
            }
            return reservation!;
        }

        public async Task<IEnumerable<Airline>> GetAirlinesAsync()
        {
            return await _appDbContext.Airlines.ToListAsync();
        }

        public async Task<IEnumerable<TransitRouteFlight>> GetTransitRoutesByReservationIdAsync(int reservationId)
        {
            return await _appDbContext.TransitRouteFlights
                .Where(m => m.FlightReservationId == reservationId)
                .ToListAsync();
        }

        public async Task DeleteTransitRoutesByReservationIdAsync(int reservationId)
        {
            var transitRoutes = await GetTransitRoutesByReservationIdAsync(reservationId);
            if (transitRoutes.Any())
            {
                _appDbContext.TransitRouteFlights.RemoveRange(transitRoutes);
                await _appDbContext.SaveChangesAsync();
            }
        }

        public async Task AddTransitRoutesAsync(int reservationId, List<TransitRouteFlight> transitRoutes)
        {
            if (transitRoutes != null && transitRoutes.Any())
            {
                foreach (var route in transitRoutes)
                {
                    route.FlightReservationId = reservationId;
                    _appDbContext.TransitRouteFlights.Add(route);
                }
                await _appDbContext.SaveChangesAsync();
            }
        }
        public async Task<IEnumerable<FlightInfo>> GetFlightInfosAsync()
        {
            return await _appDbContext.FlightInfos.ToListAsync();
        }
        public async Task<IEnumerable<FlightInfo>> GetAllFlightsAsync()
        {
            return await _appDbContext.FlightInfos.ToListAsync();
        }
    }
}
