using System.Reflection;
using Autodesk.Revit.ApplicationServices;

namespace CodeLab.Cloud.General
{
    /// <summary>
    /// Values shared by the whole add-in, filled once when the cloud Revit starts (OnStartup).
    /// Lean version of the CodeLab Globals: no UI applications, no tooltips.
    /// </summary>
    public static class Globals
    {
        #region Properties

        /// <summary>Product name: same as the DLL, the .addin and the log prefix.</summary>
        public static string AddinName { get; set; } = "CodeLab.Cloud";

        /// <summary>Add-in version read from the DLL (change it only in the .csproj: Version).</summary>
        public static string AddinVersionNumber { get; set; } = "0.0.0";

        /// <summary>Revit year of the engine running the add-in, e.g. "2025".</summary>
        public static string RevitVersion { get; set; } = "";

        /// <summary>Revit year as a number, e.g. 2025.</summary>
        public static int RevitVersionInt { get; set; }

        /// <summary>This add-in's DLL.</summary>
        public static Assembly Assembly { get; set; } = Assembly.GetExecutingAssembly();

        /// <summary>
        /// Folder of the current job. Design Automation downloads the inputs here (input.rvt)
        /// and uploads the outputs from here (result.rvt), so relative paths point to it.
        /// </summary>
        public static string WorkingDirectory
        {
            get { return Directory.GetCurrentDirectory(); }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Fills the properties. Called once in Application.OnStartup.
        /// </summary>
        /// <param name="ctlApp">The Revit application given to OnStartup (no UI in the cloud).</param>
        public static void RegisterProperties(ControlledApplication ctlApp)
        {
            Assembly = Assembly.GetExecutingAssembly();

            RevitVersion = ctlApp.VersionNumber;
            RevitVersionInt = int.Parse(RevitVersion);

            // Version: read from the DLL, so it always matches <Version> in the .csproj
            var assemblyVersion = Assembly.GetName().Version;

            if (assemblyVersion is null)
            {
                AddinVersionNumber = "0.0.0";
            }
            else
            {
                // ToString(3) = "0.1.0" (major.minor.patch, without the 4th number)
                AddinVersionNumber = assemblyVersion.ToString(3);
            }
        }

        #endregion
    }
}
