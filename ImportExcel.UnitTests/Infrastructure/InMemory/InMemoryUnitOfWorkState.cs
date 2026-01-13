using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;

namespace ImportExcel.UnitTests.Infrastructure.InMemory
{
    internal sealed class InMemoryUnitOfWorkState
    {
        public List<DataTable> PendingTables { get; } = new List<DataTable>();
        public List<DataTable> CommittedTables { get; } = new List<DataTable>();
        public Dictionary<Type, IList> PendingEntities { get; } = new Dictionary<Type, IList>();
        public Dictionary<Type, IList> CommittedEntities { get; } = new Dictionary<Type, IList>();
    }
}
