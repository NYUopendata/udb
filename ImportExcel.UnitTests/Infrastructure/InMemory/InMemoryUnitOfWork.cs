using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using ImportExcel.Infrastructure.Abstractions;

namespace ImportExcel.UnitTests.Infrastructure.InMemory
{
    internal sealed class InMemoryUnitOfWork : IUnitOfWork
    {
        private readonly InMemoryUnitOfWorkState _state;
        private bool _completed;

        public InMemoryUnitOfWork()
            : this(new InMemoryUnitOfWorkState())
        {
        }

        public InMemoryUnitOfWork(InMemoryUnitOfWorkState state)
        {
            _state = state ?? throw new ArgumentNullException(nameof(state));
            ReportRepository = new InMemoryDataWriter(_state);
        }

        public IReportRepository ReportRepository { get; }

        public IReadOnlyList<DataTable> PendingTables => _state.PendingTables.AsReadOnly();
        public IReadOnlyList<DataTable> CommittedTables => _state.CommittedTables.AsReadOnly();

        public IBulkRepository<T> GetRepository<T>() where T : class
        {
            return new InMemoryBulkRepository<T>(_state);
        }

        public void Commit()
        {
            if (_completed)
                return;

            foreach (var table in _state.PendingTables)
            {
                _state.CommittedTables.Add(table);
            }
            _state.PendingTables.Clear();

            foreach (var entry in _state.PendingEntities)
            {
                if (!_state.CommittedEntities.TryGetValue(entry.Key, out var committed))
                {
                    committed = new ArrayList();
                    _state.CommittedEntities[entry.Key] = committed;
                }
                foreach (var item in entry.Value)
                {
                    committed.Add(item);
                }
            }
            _state.PendingEntities.Clear();

            _completed = true;
        }

        public void Rollback()
        {
            if (_completed)
                return;

            _state.PendingTables.Clear();
            _state.PendingEntities.Clear();
            _completed = true;
        }

        public void Dispose()
        {
            if (!_completed)
                Rollback();
        }
    }
}
