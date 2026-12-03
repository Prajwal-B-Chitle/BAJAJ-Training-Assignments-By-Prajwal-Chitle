using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Contract
{
    public interface IVenueRepository
    {
        Task<IEnumerable<Venue>> GetAllVenues();
        Task<Venue?> GetVenueDetails(int venueId);
        Task<Venue> AddVenue(Venue venue);
        Task<Venue?> UpdateVenue(int venueId, Venue venue);
        Task<bool> DeleteVenue(int venueId);
    }
}
