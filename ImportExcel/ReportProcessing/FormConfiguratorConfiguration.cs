using ImportExcel.ReportProcessing.Configurators;

namespace ImportExcel.ReportProcessing
{
    /// <summary>
    /// Configuration class for registering all form configurators with the factory.
    /// </summary>
    public static class FormConfiguratorConfiguration
    {
        /// <summary>
        /// Registers all form configurators with the provided factory.
        /// </summary>
        /// <param name="factory">The factory to register configurators with.</param>
        public static void RegisterAllConfigurators(FormConfiguratorFactory factory)
        {
            if (factory == null)
                throw new System.ArgumentNullException(nameof(factory));

            // Register simple configurators (title-only)
            factory.Register<HrsSv1Configurator>("HRSSV1");
            factory.Register<Hrs1Configurator>("HRS1");
            factory.Register<Hrs3Configurator>("HRS3");
            factory.Register<Hrs4Configurator>("HRS4");
            factory.Register<Hrs8DConfigurator>("HRS8D");
            factory.Register<Hrs14_2Configurator>("HRS14_2");
            factory.Register<HrsC1Configurator>("HRSC1");
            factory.Register<HrsC2Configurator>("HRSC2");
            factory.Register<Hrr2Configurator>("HRR2");
            factory.Register<Hrr3Configurator>("HRR3");
            factory.Register<Hrr7Configurator>("HRR7");
            factory.Register<Hrr9Configurator>("HRR9");
            factory.Register<Hrr11Configurator>("HRR11");
            factory.Register<Hrr12Configurator>("HRR12");
            factory.Register<Hrr13Configurator>("HRR13");
            factory.Register<Hrr14Configurator>("HRR14");
            factory.Register<Hrr15Configurator>("HRR15");
            factory.Register<Hrr16Configurator>("HRR16");
            factory.Register<Hrf1Configurator>("HRF1");
            factory.Register<Hrf8Configurator>("HRF8");
            factory.Register<Qs1Configurator>("QS1");

            // Register complex configurators (with ComboBox controls)
            factory.Register<Hrs14Configurator>("HRS14");
            factory.Register<Hrs2Configurator>("HRS2");
            factory.Register<Hrs14_1Configurator>("HRS14_1");
            factory.Register<Hrr8Configurator>("HRR8");
            factory.Register<Hrr10Configurator>("HRR10");
        }

        /// <summary>
        /// Gets the expected count of configurators that should be registered.
        /// </summary>
        public static int ExpectedConfiguratorCount => 26; // 21 simple + 5 complex
    }
}
