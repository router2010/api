using Microsoft.EntityFrameworkCore;
using System;

namespace Verisoft.Modules.Services.Repository
{
    public interface IDbContextFactory : IDisposable
    {
        DbContext GetDbContext();
    }
}