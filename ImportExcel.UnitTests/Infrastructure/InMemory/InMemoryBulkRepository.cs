using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using ImportExcel.Infrastructure.Abstractions;

namespace ImportExcel.UnitTests.Infrastructure.InMemory
{
    internal sealed class InMemoryBulkRepository<T> : IBulkRepository<T> where T : class
    {
        private readonly InMemoryUnitOfWorkState _state;

        public InMemoryBulkRepository(InMemoryUnitOfWorkState state)
        {
            _state = state ?? throw new ArgumentNullException(nameof(state));
        }

        public void BulkInsert(IEnumerable<T> entities)
        {
            if (entities == null)
                throw new ArgumentNullException(nameof(entities));

            var list = GetPendingList();
            foreach (var entity in entities)
            {
                list.Add(entity);
            }
        }

        public void BulkInsert(DataTable dataTable)
        {
            var writer = new InMemoryDataWriter(_state);
            writer.BulkInsertReport(dataTable);
        }

        private IList GetPendingList()
        {
            if (!_state.PendingEntities.TryGetValue(typeof(T), out var list))
            {
                list = new List<T>();
                _state.PendingEntities[typeof(T)] = list;
            }
            return list;
        }
    }
}
