using DetailingStudio.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DetailingStudio.Services.Tests.Helpers
{
    public static class TestDb
    {
        public static DetailingStudioDbContext CreateContext()
        {
            DbContextOptions<DetailingStudioDbContext> options =
            new DbContextOptionsBuilder<DetailingStudioDbContext>() 
                    .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;


            DetailingStudioDbContext context = new DetailingStudioDbContext(options);

            context.Database.EnsureCreated();
            return context;
        }
    }
}
