using Microsoft.EntityFrameworkCore;
using System;


namespace Verisoft.Modules.Services.Repository
{
    public class DbContextFactory : IDbContextFactory
    {
        private readonly DbContext _context;

        public DbContextFactory()
        {
            _context = new StockTrackingEntities();
        }

        public DbContext GetDbContext()
        {
            return _context;
        }

        public void Dispose()
        {
            if (_context != null)
            {
                _context.Dispose();
                GC.SuppressFinalize(this);
            }
        }
    }
}