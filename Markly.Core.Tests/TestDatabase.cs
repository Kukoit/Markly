using System;
using Markly.Core.Data;
using Markly.Core.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Markly.Core.Tests
{
    // Creates a fresh, empty SQLite database in memory for one test
    public class TestDatabase : IDisposable
    {
        private readonly SqliteConnection _connection;

        public AppDbContext Context { get; }

        public TestDatabase()
        {
            // ":memory:" = the database lives in memory, only as long as the connection is open
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            Context = new AppDbContext(options);
            Context.Database.EnsureCreated();   // creates all tables
        }

        // Adds a test user (bookmarks need an existing user because of the foreign key)
        public string AddUser(string id)
        {
            Context.Users.Add(new User
            {
                Id = id,
                UserName = id + "@test.com",
                Email = id + "@test.com"
            });
            Context.SaveChanges();
            return id;
        }

        // Runs automatically when the test is finished: closes the connection, the database is gone
        public void Dispose()
        {
            Context.Dispose();
            _connection.Dispose();
        }
    }
}