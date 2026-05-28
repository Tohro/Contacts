using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Testcontainers.PostgreSql;
using Contacts.Storage;

namespace Tests
{
    public class StorageTestFixture : IAsyncLifetime
    {
        private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder("postgres:17").Build();
        public DbContextContacts GetDbContext =>
            new(new DbContextOptionsBuilder<DbContextContacts>()
                .UseNpgsql(_dbContainer.GetConnectionString()).Options);

        public virtual async Task InitializeAsync()
        {
            await _dbContainer.StartAsync();
            var categoryDbContext = GetDbContext;
            await categoryDbContext.Database.MigrateAsync();
        }

        public async Task DisposeAsync()
        {
            await _dbContainer.DisposeAsync();
        }
    }
}
