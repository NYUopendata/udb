using System;
using System.Linq;
using IntellectualProperty.Domain.AggregatesModel;
using IntellectualProperty.Infrastructure;
using IntellectualProperty.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using IntellectualProperty.Unittests.Builder;
using Xunit;
using Microsoft.EntityFrameworkCore.Diagnostics;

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
            .ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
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

        [Fact]
        [Trait("IntellectualPropertyContext","GetAsync")]
        public void IntellectualPropertyRepository_IfGetAsyncById_ShouldBeReturnData()
        {
            //Given
            IIntellectualPropertyRepository repo = new IntellectualPropertyRepository(_inMemory.Context);
            //When
            var data = repo.GetAsync("12345").Result;
            //Then
            Assert.NotNull(data);
            Assert.True(data.Year == 109);
            Assert.True(data.IntellectualKey == "12345");
            Assert.True(data.IntellectualSerialKey == 1);
            Assert.True(data.DataSource == "Test");
            Assert.True(data.UniversityKey == "12345678");
            //Assert.True(data.Kind == "現金金額");
            Assert.True(data.KindId == "Cash");
            Assert.True(data.OrganizeList.Count == 11);
            //Assert.True(data.OrganizeList.Where(x => x.Id==string.Empty&&x.Name==string.Empty&&x.Dollar==0).Count()==0);
            Assert.True(data.HaveData == "Y");
            Assert.True(data.Active == "Y");
            Assert.True(data.TrxUserKey == "12345");
            Assert.True(data.TrxUserSerialKey == 1);
        }

        [Fact]
        [Trait("IntellectualPropertyContext","GetListAsync")]
        public void IntellectualPropertyRepository_IfGetListAsync_ShouldBeReturnAllData()
        {
            //Given
            int dbRowCount = _inMemory.Context.intellectualProperties.Count();
            IIntellectualPropertyRepository repo = new IntellectualPropertyRepository(_inMemory.Context);
            //When
            var data = repo.GetListAsync().Result;
            //Then
            Assert.True(data.Count() == dbRowCount);
        }

        [Fact]
        [Trait("IntellectualPropertyContext","Add")]
        public void IntellectualPropertyRepository_IfAdd_ShouldBeReturnSuccess()
        {
            //Given
            IIntellectualPropertyRepository repo = new IntellectualPropertyRepository(_inMemory.Context);
            int beforeAddCount = repo.GetListAsync().Result.Count;
           
            //When
            repo.Add(FakeIntellectuallPropertyBuilder.CreateFakeObject());
            _inMemory.Context.SaveChangesAsync();
            int afterCount = repo.GetListAsync().Result.Count;
            //Then
            Assert.True(beforeAddCount+1 == afterCount);
        }

        [Fact]
        [Trait("IntellectualPropertyContext","BeginTransationNoCommit")]
        public void IntellectualPropertyRepository_IfAddWhenNoCommitTransation_ShouldBeNoChange()
        {
            //Given
            IIntellectualPropertyRepository repo = new IntellectualPropertyRepository(_inMemory.Context);
            int beforeAddCount = repo.GetListAsync().Result.Count;

            //When
            _inMemory.Context.BeginTransactionAsync().GetAwaiter();
            repo.Add(FakeIntellectuallPropertyBuilder.CreateFakeObject());
            int afterCount = repo.GetListAsync().Result.Count;
            //Then
            Assert.True(beforeAddCount== afterCount);
        }

        [Fact]
        [Trait("IntellectualPropertyContext","Commit")]
        public void IntellectualPropertyRepository_IfAddWhenCommitTransation_ShouldBeSuccess()
        {
            //Given
            IIntellectualPropertyRepository repo = new IntellectualPropertyRepository(_inMemory.Context);
            int beforeAddCount = repo.GetListAsync().Result.Count;

            //When
            _inMemory.Context.BeginTransactionAsync().GetAwaiter();
            var transation = _inMemory.Context.GetCurrentTransaction();
            repo.Add(FakeIntellectuallPropertyBuilder.CreateFakeObject());
            _inMemory.Context.CommitTransactionAsync(transation).GetAwaiter();
            int afterCount = repo.GetListAsync().Result.Count;

            //Then
            Assert.True(beforeAddCount+1== afterCount);
        }

        [Fact]
        [Trait("IntellectualPropertyContext","Update")]
        public void IntellectualPropertyRepository_IfUpdate_ShouldBeReturnSuccess()
        {
            //Given
            IIntellectualPropertyRepository repo = new IntellectualPropertyRepository(_inMemory.Context);
            //When
            repo.Add(FakeIntellectuallPropertyBuilder.CreateFakeObject());
            _inMemory.Context.SaveChangesAsync();
            var updateItem = repo.GetAsync("1234567").Result;
            updateItem.SetPublishStatus();
            repo.Update(updateItem);
            _inMemory.Context.SaveChangesAsync();
            var afterUpdate = repo.GetAsync("1234567").Result;
            //Then
            Assert.Equal("Y",afterUpdate.Active);
        }

    }
}