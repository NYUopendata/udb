using ImportExcel.Interface;
using System;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing
{
    /// <summary>
    /// Factory for creating form configurators based on report type.
    /// </summary>
    public class FormConfiguratorFactory
    {
        private readonly Dictionary<string, Func<IFormConfigurator>> _configurators;

        public FormConfiguratorFactory()
        {
            _configurators = new Dictionary<string, Func<IFormConfigurator>>(StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Registers a configurator with the factory.
        /// </summary>
        /// <typeparam name="T">The configurator type.</typeparam>
        /// <param name="reportType">The report type identifier.</param>
        public void Register<T>(string reportType) where T : IFormConfigurator, new()
        {
            _configurators[reportType] = () => new T();
        }

        /// <summary>
        /// Registers a configurator with a factory method.
        /// </summary>
        /// <param name="reportType">The report type identifier.</param>
        /// <param name="factory">Factory method to create the configurator.</param>
        public void Register(string reportType, Func<IFormConfigurator> factory)
        {
            _configurators[reportType] = factory;
        }

        /// <summary>
        /// Creates a configurator for the specified report type.
        /// </summary>
        /// <param name="reportType">The report type identifier.</param>
        /// <returns>The configurator instance.</returns>
        /// <exception cref="InvalidOperationException">If the report type is not registered.</exception>
        public IFormConfigurator Create(string reportType)
        {
            if (!_configurators.TryGetValue(reportType, out var factory))
            {
                throw new InvalidOperationException($"No configurator registered for report type: {reportType}");
            }

            return factory();
        }

        /// <summary>
        /// Checks if a configurator is registered for the specified report type.
        /// </summary>
        /// <param name="reportType">The report type identifier.</param>
        /// <returns>True if registered, false otherwise.</returns>
        public bool IsRegistered(string reportType)
        {
            return _configurators.ContainsKey(reportType);
        }

        /// <summary>
        /// Gets the count of registered configurators.
        /// </summary>
        public int RegisteredCount => _configurators.Count;
    }
}
