namespace CodeLab.Cloud.Utilities
{
    /// <summary>
    /// IFC export for the cloud. IFC export is supported by Design Automation since the 2019 engine
    /// (Navisworks/NWC is NOT: see the Restrictions page of the APS documentation).
    /// </summary>
    public static class IfcExport_Utilities
    {
        /// <summary>IFC schema used when params.json does not say one ("IFC2x3" = Coordination View 2.0).</summary>
        public const string DEFAULT_IFC_VERSION = "IFC2x3";

        /// <summary>
        /// Translates the IFC schema text of params.json into the Revit API value.
        /// "IFC2x3" → IFC 2x3 Coordination View 2.0 · "IFC4" → IFC4 Reference View
        /// (the same two defaults offered by the Revit export window).
        /// </summary>
        /// <param name="ifcVersionText">"IFC2x3" or "IFC4" (any case). Empty = DEFAULT_IFC_VERSION.</param>
        /// <returns>The IFCVersion for IFCExportOptions.FileVersion.</returns>
        /// <exception cref="ArgumentException">Unknown text: the router writes it in the log.</exception>
        public static IFCVersion GetIfcVersion(string ifcVersionText)
        {
            var text = ifcVersionText;
            if (string.IsNullOrWhiteSpace(text) == true)
            {
                text = DEFAULT_IFC_VERSION;
            }

            var key = text.Trim().ToUpperInvariant();

            if (key == "IFC2X3")
            {
                return IFCVersion.IFC2x3CV2;
            }
            else if (key == "IFC4")
            {
                return IFCVersion.IFC4RV;
            }
            else
            {
                throw new ArgumentException("Unknown IFC version '" + ifcVersionText + "'. Use IFC2x3 or IFC4.");
            }
        }

        /// <summary>
        /// Export options WITHOUT a saved setup: only the schema and the view, everything else is the exporter default.
        /// With a setup, use IfcSetup_Utilities.CreateOptions instead.
        /// </summary>
        /// <param name="ifcVersionText">"IFC2x3" or "IFC4". Empty = DEFAULT_IFC_VERSION.</param>
        /// <param name="view">Only what this 3D view shows; null = the whole model.</param>
        /// <returns>The options, ready for ExportIfc.</returns>
        public static IFCExportOptions CreateOptions(string ifcVersionText, View3D view)
        {
            // Options always filled in: with null options Revit exports an empty project
            var options = new IFCExportOptions();
            options.FileVersion = GetIfcVersion(ifcVersionText);

            if (view is null)
            {
                // Whole model: FilterViewId stays invalid
            }
            else
            {
                options.FilterViewId = view.Id;
            }

            return options;
        }

        /// <summary>
        /// Exports the document to IFC.
        /// REQUIRES AN OPEN TRANSACTION: the IFC export changes the model temporarily (Revit API rule).
        /// This method does not open it: the command does (Start → ExportIfc → RollBack), like every model change.
        /// </summary>
        /// <param name="doc">The document to export.</param>
        /// <param name="folder">Output folder (in Design Automation: the results folder, Globals.ResultsDirectory).</param>
        /// <param name="fileName">Output file name, e.g. "model.ifc".</param>
        /// <param name="options">From CreateOptions (no setup) or IfcSetup_Utilities.CreateOptions (with setup).</param>
        /// <returns>The full path of the IFC file.</returns>
        public static string ExportIfc(Document doc, string folder, string fileName, IFCExportOptions options)
        {
            // Revit adds ".ifc" to the name: pass it without the extension
            var nameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
            var expectedPath = Path.Combine(folder, nameWithoutExtension + ".ifc");

            bool exported = doc.Export(folder, nameWithoutExtension, options);

            if (exported == false)
            {
                throw new InvalidOperationException("Revit returned false for the IFC export");
            }

            // Safety net: if Revit wrote the file without the extension, rename it to the expected name
            var pathWithoutExtension = Path.Combine(folder, nameWithoutExtension);
            if (File.Exists(expectedPath) == false && File.Exists(pathWithoutExtension) == true)
            {
                File.Move(pathWithoutExtension, expectedPath);
            }

            if (File.Exists(expectedPath) == false)
            {
                throw new FileNotFoundException("The IFC file was not created", expectedPath);
            }

            return expectedPath;
        }
    }
}
