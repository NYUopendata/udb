using ImportExcel.Interface;
using System;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing
{
    /// <summary>
    /// Factory for creating report processor instances based on report type.
    /// Supports both delegate-based registration and direct type registration.
    /// </summary>
    public class ReportProcessorFactory
    {
        private readonly Dictionary<string, Func<IReportProcessor>> _processorFactories;
        private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// Initializes a new instance of ReportProcessorFactory.
        /// </summary>
        /// <param name="serviceProvider">Optional service provider for dependency injection.</param>
        public ReportProcessorFactory(IServiceProvider serviceProvider = null)
        {
            _processorFactories = new Dictionary<string, Func<IReportProcessor>>(StringComparer.OrdinalIgnoreCase);
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Registers a processor factory function for a specific report type.
        /// </summary>
        /// <param name="reportType">The report type identifier (string).</param>
        /// <param name="factory">Function that creates the processor instance.</param>
        public void Register(string reportType, Func<IReportProcessor> factory)
        {
            if (string.IsNullOrWhiteSpace(reportType))
                throw new ArgumentException("Report type cannot be null or empty", nameof(reportType));

            if (factory == null)
                throw new ArgumentNullException(nameof(factory));

            _processorFactories[reportType] = factory;
        }

        /// <summary>
        /// Registers a processor type for a specific report type using service provider.
        /// </summary>
        /// <typeparam name="TProcessor">The processor type to register.</typeparam>
        /// <param name="reportType">The report type identifier (string).</param>
        public void Register<TProcessor>(string reportType) where TProcessor : IReportProcessor, new()
        {
            Register(reportType, () =>
            {
                // If service provider is available and processor is registered, use it
                if (_serviceProvider != null)
                {
                    var service = _serviceProvider.GetService(typeof(TProcessor));
                    if (service != null) return (IReportProcessor)service;
                }

                // Fall back to simple instantiation
                return new TProcessor();
            });
        }

        /// <summary>
        /// Registers a processor type using the enum value.
        /// </summary>
        /// <typeparam name="TProcessor">The processor type to register.</typeparam>
        /// <param name="reportType">The report type enum value.</param>
        public void Register<TProcessor>(ReportType reportType) where TProcessor : IReportProcessor, new()
        {
            Register<TProcessor>(reportType.GetDescription());
        }

        /// <summary>
        /// Creates a processor instance for the specified report type.
        /// </summary>
        /// <param name="reportType">The report type identifier (string).</param>
        /// <returns>The created processor instance.</returns>
        /// <exception cref="NotSupportedException">Thrown when report type is not registered.</exception>
        public IReportProcessor Create(string reportType)
        {
            if (string.IsNullOrWhiteSpace(reportType))
                throw new ArgumentException("Report type cannot be null or empty", nameof(reportType));

            if (!_processorFactories.TryGetValue(reportType, out var factory))
            {
                throw new NotSupportedException(
                    $"Report type '{reportType}' is not registered. " +
                    $"Please register a processor for this type using the Register method.");
            }

            return factory();
        }

        /// <summary>
        /// Creates a processor instance for the specified report type enum.
        /// </summary>
        /// <param name="reportType">The report type enum value.</param>
        /// <returns>The created processor instance.</returns>
        public IReportProcessor Create(ReportType reportType)
        {
            return Create(reportType.GetDescription());
        }

        /// <summary>
        /// Checks if a processor is registered for the specified report type.
        /// </summary>
        /// <param name="reportType">The report type identifier (string).</param>
        /// <returns>True if registered, false otherwise.</returns>
        public bool IsRegistered(string reportType)
        {
            return !string.IsNullOrWhiteSpace(reportType) &&
                   _processorFactories.ContainsKey(reportType);
        }

        /// <summary>
        /// Checks if a processor is registered for the specified report type enum.
        /// </summary>
        /// <param name="reportType">The report type enum value.</param>
        /// <returns>True if registered, false otherwise.</returns>
        public bool IsRegistered(ReportType reportType)
        {
            return IsRegistered(reportType.GetDescription());
        }

        /// <summary>
        /// Gets the count of registered processors.
        /// </summary>
        public int RegisteredCount => _processorFactories.Count;

        /// <summary>
        /// Clears all registered processors.
        /// </summary>
        public void Clear()
        {
            _processorFactories.Clear();
        }
    }
}
