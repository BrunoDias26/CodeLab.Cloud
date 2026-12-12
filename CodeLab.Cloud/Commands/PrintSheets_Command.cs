using System.Globalization;
using CodeLab.Cloud.General;
using CodeLab.Cloud.Utilities;

namespace CodeLab.Cloud.Commands
{
    /// <summary>
    /// Prints the sheets of a print set to ONE combined PDF (results\sheets.pdf, goes to the result zip).
    /// The model itself is not changed.
    /// Cloud version of "Print → Bluebeam PDF": the print set and the PDF export setup are saved in the model,
    /// and the "pdf" block of params.json says their names:
    /// {"commands": ["PrintSheets"], "pdf": {"sheetSet": "Arch - All Sheets", "setup": "PRINT SET"}}
    /// </summary>
    public static class PrintSheets_Command
    {
        /// <summary>Name used by the router (the "commands" of params.json) and shown in the log.</summary>
        public const string COMMAND_NAME = "PrintSheets";

        /// <summary>Output file inside the results folder.</summary>
        public const string RESULT_FILE_NAME = "sheets.pdf";

        /// <summary>
        /// Runs the command on the input model.
        /// </summary>
        /// <param name="doc">The input model, already opened by Design Automation.</param>
        /// <param name="jobParams">The params.json answers (both names are required).</param>
        /// <returns>Success with the number of sheets, or failure with the reason.</returns>
        public static CommandResult Execute(Document doc, JobParams jobParams)
        {
            // 1. Choices: no defaults here, the print set and the setup must be named
            if (jobParams is null)
            {
                return CommandResult.Failure(COMMAND_NAME + " needs " + JobParams_Utilities.PARAMS_FILE_NAME
                    + " with the \"pdf\" block (sheetSet + setup)");
            }

            var settings = jobParams.Pdf;

            if (string.IsNullOrWhiteSpace(settings.SheetSet) == true)
            {
                return CommandResult.Failure("Set \"pdf.sheetSet\" in params.json. Print sets in the model: "
                    + GetList(PdfExport_Utilities.GetSheetSetNames(doc)));
            }

            if (string.IsNullOrWhiteSpace(settings.Setup) == true)
            {
                return CommandResult.Failure("Set \"pdf.setup\" in params.json. PDF setups in the model: "
                    + GetList(PdfExport_Utilities.GetSetupNames(doc)));
            }

            // 2. Print set: WHICH sheets
            var sheetSet = PdfExport_Utilities.GetSheetSet(doc, settings.SheetSet);

            if (sheetSet is null)
            {
                return CommandResult.Failure("Print set not found: '" + settings.SheetSet + "'. Print sets in the model: "
                    + GetList(PdfExport_Utilities.GetSheetSetNames(doc)));
            }

            Log.Info("Print set: " + sheetSet.Name);

            var sheetIds = PdfExport_Utilities.GetSheetIds(sheetSet);

            if (sheetIds.Count == 0)
            {
                return CommandResult.Failure("The print set '" + sheetSet.Name + "' has no sheet to print");
            }

            Log.Info("Sheets: " + sheetIds.Count);

            // 3. PDF export setup: HOW to print (paper, zoom, color...)
            var options = PdfExport_Utilities.GetSetupOptions(doc, settings.Setup);

            if (options is null)
            {
                return CommandResult.Failure("PDF setup not found: '" + settings.Setup + "' (exact name). PDF setups in the model: "
                    + GetList(PdfExport_Utilities.GetSetupNames(doc)));
            }

            Log.Info("PDF setup: " + settings.Setup.Trim());
            Log.Info(PdfExport_Utilities.DescribeOptions(options));

            if (options.Combine == false)
            {
                Log.Warning("The setup makes one PDF per sheet: combined into one file here (" + RESULT_FILE_NAME + ")");
            }

            // 4. Export: no transaction, the PDF export does not change the model
            var path = PdfExport_Utilities.ExportPdf(doc, Globals.ResultsDirectory, RESULT_FILE_NAME, sheetIds, options);

            // 5. Inform
            var sizeMegabytes = new FileInfo(path).Length / 1048576.0;
            Log.Info(RESULT_FILE_NAME + " saved (" + sizeMegabytes.ToString("0.00", CultureInfo.InvariantCulture) + " MB)");

            return CommandResult.Success("PDF exported (" + sheetIds.Count + " sheets)");
        }

        // "a, b, c" or "(none)": shown when a name of params.json is wrong
        private static string GetList(List<string> names)
        {
            if (names.Count == 0)
            {
                return "(none)";
            }
            else
            {
                return string.Join(", ", names);
            }
        }
    }
}
