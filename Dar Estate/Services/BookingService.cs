using Dar_Estate.Data;
using Dar_Estate.Models;
using Dar_Estate.Models.Enums;
using Dar_Estate.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dar_Estate.Services
{
    public class BookingService : IBookingService
    {
        private readonly ApplicationDbContext _context;

        public BookingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateBookingAsync(string buyerId, int propertyId, DateTime bookingDate)
        {
            var property = await _context.Properties.FindAsync(propertyId);
            if (property == null) return;

            var booking = new Booking
            {
                BuyerId = buyerId,
                SellerId = property.AgentId,
                PropertyId = propertyId,
                BookingDate = bookingDate,
                Status = BookingStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBookingStatusAsync(int bookingId, BookingStatus status)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking != null)
            {
                booking.Status = status;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Booking>> GetBookingsForUserAsync(string userId, bool isSeller)
        {
            var query = _context.Bookings
                .Include(b => b.Property)
                .Include(b => b.Buyer)
                .Include(b => b.Seller);

            if (isSeller)
                return await query.Where(b => b.SellerId == userId).OrderByDescending(b => b.CreatedAt).ToListAsync();
            else
                return await query.Where(b => b.BuyerId == userId).OrderByDescending(b => b.CreatedAt).ToListAsync();
        }

        public async Task<List<Booking>> GetAllBookingsAsync()
        {
            return await _context.Bookings
                .Include(b => b.Property)
                .Include(b => b.Buyer)
                .Include(b => b.Seller)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<Booking?> GetBookingByIdAsync(int id)
        {
            return await _context.Bookings
                .Include(b => b.Property)
                .Include(b => b.Buyer)
                .Include(b => b.Seller)
                .FirstOrDefaultAsync(b => b.Id == id);
        }
    }
}
