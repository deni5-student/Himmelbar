using Himmelbar.Data;
using Himmelbar.Models;
using Microsoft.EntityFrameworkCore;

namespace Himmelbar.Repositories
{
    public class OrderRepository
    {
        private readonly ApplicationDbContext context;

        public OrderRepository(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task AddAsync(Order order)
        {
            try
            {
                context.Orders.Add(order);
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                context.ChangeTracker.Clear();

                throw new InvalidOperationException(
                    "Lagerbeholdningen er blevet ændret. Prøv igen.");
            }
            catch
            {
                context.ChangeTracker.Clear();
                throw;
            }

            context.ChangeTracker.Clear();
        }


        public async Task<List<Order>> GetByGuestIdAsync(
            string guestId,
            string? phoneNumber = null)
        {
            return await context.Orders
                .AsNoTracking()
                .Include(order => order.OrderLines)
                .Where(order =>
                    order.GuestId == guestId ||
                    (order.GuestId == null &&
                     !string.IsNullOrEmpty(phoneNumber) &&
                     order.PhoneNumber == phoneNumber))
                .OrderByDescending(order => order.CreatedAt)
                .ToListAsync();
        }
    }
}