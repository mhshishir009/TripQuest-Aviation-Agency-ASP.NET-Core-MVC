using CoreIdentityWithOWIN.Models;

namespace CoreIdentityWithOWIN.Repositories
{
    public interface IFlightReservationRepository
    {
        Task<IEnumerable<FlightReservation>> GetReservationsAsync(string? searchTerm = null, string? sortOrder = null, bool? isPaid = null);
        Task<FlightReservation?> GetReservationByIdAsync(int id);
        Task<FlightReservation> AddReservationAsync(FlightReservation reservation);
        Task<FlightReservation> UpdateReservationAsync(FlightReservation reservation);
        Task<FlightReservation> DeleteReservationAsync(int id);
        Task<IEnumerable<Airline>> GetAirlinesAsync();
        Task<IEnumerable<FlightInfo>> GetFlightInfosAsync();

        Task<IEnumerable<TransitRouteFlight>> GetTransitRoutesByReservationIdAsync(int reservationId);
        Task DeleteTransitRoutesByReservationIdAsync(int reservationId);
        Task AddTransitRoutesAsync(int reservationId, List<TransitRouteFlight> transitRoutes);
        Task<IEnumerable<FlightInfo>> GetAllFlightsAsync();
    }
}
