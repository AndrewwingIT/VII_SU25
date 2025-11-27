using OfficeOpenXml;
using System;

namespace Service
{
    /// <summary>
    /// Static class to initialize EPPlus license for the entire Service library
    /// </summary>
    public static class ServiceInitializer
    {
        private static bool _isInitialized = false;
        private static readonly object _lock = new object();

        /// <summary>
        /// Initialize EPPlus license - call this once at application startup
        /// </summary>
        public static void Initialize()
        {
            if (_isInitialized)
                return;

            lock (_lock)
            {
                if (_isInitialized)
                    return;

                // EPPlus 8 requires accepting the noncommercial license
                ExcelPackage.License.SetNonCommercialPersonal("Laazy");

                _isInitialized = true;
            }
        }
    }
}
