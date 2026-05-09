using Dar_Estate.Models;
using Dar_Estate.Models.Enums;

namespace Dar_Estate.Services.Interfaces
{
    public interface IBookingService
    {
        Task CreateBookingAsync(string buyerId, int propertyId, DateTime bookingDate);
        Task UpdateBookingStatusAsync(int bookingId, BookingStatus status);
        Task<List<Booking>> GetBookingsForUserAsync(string userId, bool isSeller);
        Task<List<Booking>> GetAllBookingsAsync();
        Task<Booking?> GetBookingByIdAsync(int id);
    }
}
