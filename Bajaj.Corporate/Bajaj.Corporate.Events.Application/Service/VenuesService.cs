using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Service
{
    public class VenuesService
    {
        private readonly IVenueRepository _venueRepository;

        public VenuesService(IVenueRepository venueRepository)
        {
            _venueRepository = venueRepository;
        }

        public async Task<IEnumerable<Venue>> GetAllVenues()
        {
            return await _venueRepository.GetAllVenues();
        }

        public async Task<Venue?> GetVenueDetails(int venueId)
        {
            return await _venueRepository.GetVenueDetails(venueId);
        }

        public async Task<Venue> AddVenue(Venue venue)
        {
            return await _venueRepository.AddVenue(venue);
        }

        public async Task<Venue?> UpdateVenue(int venueId, Venue venue)
        {
            return await _venueRepository.UpdateVenue(venueId, venue);
        }

        public async Task<bool> DeleteVenue(int venueId)
        {
            return await _venueRepository.DeleteVenue(venueId);
        }
    }
}
