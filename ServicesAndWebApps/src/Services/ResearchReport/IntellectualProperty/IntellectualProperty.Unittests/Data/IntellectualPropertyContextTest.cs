using System;
using System.Linq;
using IntellectualProperty.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace IntellectualProperty.Unittests.Data
{

    public class InMemoryDbContextFixture : IDisposable
    {
        private IntellectualPropertyContext _context;

        public IntellectualPropertyContext Context => _context;

        public InMemoryDbContextFixture()
        {
            var options = new DbContextOptionsBuilder<IntellectualPropertyContext>()
            .UseInMemoryDatabase("IntellectualProperty")
            .Options;
            _context = new IntellectualPropertyContext(options);
            _context.Database.EnsureCreated();
            IntellectualPropertySeed data = new IntellectualPropertySeed();
            data.SeedAsync(_context).GetAwaiter();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }

    public class IntellectualPropertyContextTest
    {
        InMemoryDbContextFixture _inMemory;
        // private IntellectualPropertyContext _context;
        public IntellectualPropertyContextTest()
        {
            _inMemory = new InMemoryDbContextFixture();
        }

        [Fact]
        [Trait("IntellectualPropertyContext","TableCreated")]
        public void IntellectualPropertyContext_IfNotConfigured_ShouldBeInMemoneryCreated()
        {
            //When
            var intellectualProperties = _inMemory.Context.intellectualProperties;
            //Then
            Assert.NotNull(intellectualProperties);
            Assert.True(intellectualProperties.Count() > 0);
        }
    }
}