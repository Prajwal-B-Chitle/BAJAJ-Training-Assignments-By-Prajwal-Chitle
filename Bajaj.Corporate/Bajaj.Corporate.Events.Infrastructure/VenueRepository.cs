using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Infrastructure
{
    public class VenueRepository : IVenueRepository
    {
        private readonly DbContext _context;

        public VenueRepository(DbContext context) => _context = context;

        public async Task<IEnumerable<Venue>> GetAllVenues() => await _context.Venues.ToListAsync();

        public async Task<Venue?> GetVenueDetails(int venueId) => await _context.Venues
            .Include(v => v.Organization)
            .Include(v => v.Events)
            .FirstOrDefaultAsync(v => v.Id == venueId);

        public async Task<Venue> AddVenue(Venue venue)
        {
            await ValidateOrganization(venue.OrganizationId);
            _context.Venues.Add(venue);
            await _context.SaveChangesAsync();
            return venue;
        }

        public async Task<Venue?> UpdateVenue(int venueId, Venue venue)
        {
            var existing = await _context.Venues.FirstOrDefaultAsync(v => v.Id == venueId);
            if (existing == null) return null;
            await ValidateOrganization(venue.OrganizationId);
            existing.OrganizationId = venue.OrganizationId;
            existing.Name = venue.Name;
            existing.LocationType = venue.LocationType;
            existing.AddressOrLink = venue.AddressOrLink;
            existing.MaxCapacity = venue.MaxCapacity;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteVenue(int venueId)
        {
            var venue = await _context.Venues.FirstOrDefaultAsync(v => v.Id == venueId);
            if (venue == null) return false;
            if (await _context.Events.AnyAsync(e => e.VenueId == venueId))
                throw new InvalidOperationException("Venue cannot be deleted while events use it.");
            _context.Venues.Remove(venue);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task ValidateOrganization(int organizationId)
        {
            if (!await _context.Organizations.AnyAsync(o => o.Id == organizationId))
                throw new ArgumentException("Organization does not exist.");
        }
    }
}
