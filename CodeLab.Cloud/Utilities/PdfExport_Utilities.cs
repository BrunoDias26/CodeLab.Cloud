using CodeLab.Cloud.General;

namespace CodeLab.Cloud.Utilities
{
    /// <summary>
    /// PDF export for the cloud. Design Automation has no printers (no Bluebeam, no "Microsoft Print to PDF"):
    /// sheets are "printed" with the native PDF export of Revit 2022+ (Document.Export with PDFExportOptions).
    /// The print set (ViewSheetSet) says WHICH sheets; the PDF export setup (ExportPDFSettings) says HOW.
    /// Both are saved in the model.
    /// </summary>
    public static class PdfExport_Utilities
    {
        /// <summary>
        /// Finds a print set (View/Sheet Set) saved in the model, ignoring upper/lower case.
        /// </summary>
        /// <param name="doc">The document.</param>
        /// <param name="sheetSetName">e.g. "Arch - All Sheets".</param>
        /// <returns>The print set, or null when the name does not exist.</returns>
        public static ViewSheetSet GetSheetSet(Document doc, string sheetSetName)
        {
            var collector = new FilteredElementCollector(doc).OfClass(typeof(ViewSheetSet));

            foreach (ViewSheetSet sheetSet in collector)
            {
                if (string.Equals(sheetSet.Name, sheetSetName.Trim(), StringComparison.OrdinalIgnoreCase) == true)
                {
                    return sheetSet;
                }
            }

            return null;
        }

        /// <summary>
        /// Names of all print sets saved in the model (alphabetical): shown in the log when a name is wrong.
        /// </summary>
        /// <param name="doc">The document.</param>
        /// <returns>The names; empty list when the model has none.</returns>
        public static List<string> GetSheetSetNames(Document doc)
        {
            var names = new List<string>();
            var collector = new FilteredElementCollector(doc).OfClass(typeof(ViewSheetSet));

            foreach (ViewSheetSet sheetSet in collector)
            {
                names.Add(sheetSet.Name);
            }

            names.Sort(StringComparer.OrdinalIgnoreCase);
            return names;
        }

        /// <summary>
        /// The sheets of a print set, in sheet number order (the page order of the combined PDF).
        /// Views that are not sheets (a print set may hold plain views) and placeholder sheets
        /// (no drawing to print) are skipped with a warning in the log.
        /// </summary>
        /// <param name="sheetSet">From GetSheetSet.</param>
        /// <returns>The sheet ids; empty list when the set has no printable sheet.</returns>
        public static List<ElementId> GetSheetIds(ViewSheetSet sheetSet)
        {
            var sheets = new List<ViewSheet>();
            var skipped = new List<string>();

            foreach (View view in sheetSet.Views)
            {
                var sheet = view as ViewSheet;

                if (sheet is null)
                {
                    skipped.Add(view.Name + " (not a sheet)");
                }
                else if (sheet.IsPlaceholder == true)
                {
                    skipped.Add(sheet.SheetNumber + " - " + sheet.Name + " (placeholder)");
                }
                else
                {
                    sheets.Add(sheet);
                }
            }

            if (skipped.Count > 0)
            {
                Log.Warning(skipped.Count + " view(s) of the print set skipped: " + string.Join(", ", skipped));
            }

            sheets.Sort((a, b) => string.Compare(a.SheetNumber, b.SheetNumber, StringComparison.OrdinalIgnoreCase));

            var ids = new List<ElementId>();
            foreach (var sheet in sheets)
            {
                ids.Add(sheet.Id);
            }

            return ids;
        }

        /// <summary>
        /// Reads a PDF export setup saved in the model (Export PDF window → setup name), e.g. "PRINT SET".
        /// The name must match exactly (Revit rule of ExportPDFSettings.FindByName).
        /// </summary>
        /// <param name="doc">The document.</param>
        /// <param name="setupName">The setup name.</param>
        /// <returns>The options of the setup, or null when the name does not exist.</returns>
        public static PDFExportOptions GetSetupOptions(Document doc, string setupName)
        {
            var pdfSettings = ExportPDFSettings.FindByName(doc, setupName.Trim());

            if (pdfSettings is null)
            {
                return null;
            }
            else
            {
                return pdfSettings.GetOptions();
            }
        }

        /// <summary>
        /// Names of all PDF export setups saved in the model (alphabetical): shown in the log when a name is wrong.
        /// </summary>
        /// <param name="doc">The document.</param>
        /// <returns>The names; empty list when the model has none.</returns>
        public static List<string> GetSetupNames(Document doc)
        {
            var names = new List<string>();
            var collector = new FilteredElementCollector(doc).OfClass(typeof(ExportPDFSettings));

            foreach (ExportPDFSettings pdfSettings in collector)
            {
                names.Add(pdfSettings.Name);
            }

            names.Sort(StringComparer.OrdinalIgnoreCase);
            return names;
        }

        /// <summary>
        /// One line with the main options of the setup, for the log (paper, orientation, zoom, color, quality).
        /// </summary>
        /// <param name="options">From GetSetupOptions.</param>
        /// <returns>e.g. "Paper ARCH_E1 | Landscape | Zoom 100% | Color | DPI600".</returns>
        public static string DescribeOptions(PDFExportOptions options)
        {
            string zoomText;

            if (options.ZoomType == ZoomType.Zoom)
            {
                zoomText = "Zoom " + options.ZoomPercentage + "%";
            }
            else
            {
                zoomText = "Fit to page";
            }

            return "Paper " + options.PaperFormat
                + " | " + options.PaperOrientation
                + " | " + zoomText
                + " | " + options.ColorDepth
                + " | " + options.ExportQuality;
        }

        /// <summary>
        /// Exports the sheets to ONE combined PDF. Does not need a transaction (the model is not changed).
        /// Combine and FileName of the options are overwritten here, so the file always gets the expected name
        /// (the command's RESULT_FILE_NAME), whatever the saved setup says.
        /// </summary>
        /// <param name="doc">The document to export.</param>
        /// <param name="folder">Output folder (in Design Automation: the results folder, Globals.ResultsDirectory).</param>
        /// <param name="fileName">Output file name, e.g. "sheets.pdf".</param>
        /// <param name="sheetIds">From GetSheetIds: the page order of the PDF.</param>
        /// <param name="options">From GetSetupOptions.</param>
        /// <returns>The full path of the PDF file.</returns>
        public static string ExportPdf(Document doc, string folder, string fileName, List<ElementId> sheetIds, PDFExportOptions options)
        {
            // Revit adds ".pdf" to the name: pass it without the extension
            var nameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
            var expectedPath = Path.Combine(folder, nameWithoutExtension + ".pdf");

            options.Combine = true;
            options.FileName = nameWithoutExtension;

            bool exported = doc.Export(folder, sheetIds, options);

            if (exported == false)
            {
                throw new InvalidOperationException("Revit returned false for the PDF export");
            }

            if (File.Exists(expectedPath) == false)
            {
                throw new FileNotFoundException("The PDF file was not created", expectedPath);
            }

            return expectedPath;
        }
    }
}
