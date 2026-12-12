namespace CodeLab.Cloud.Utilities
{
    /// <summary>
    /// Schedule export for the cloud: finds schedules by name and writes each one as a CSV file
    /// (ViewSchedule.Export, the same as Revit's "Export → Reports → Schedule", works in Design Automation).
    /// Exporting does not change the model: no transaction needed.
    /// </summary>
    public static class ScheduleExport_Utilities
    {
        /// <summary>Extension of the exported files.</summary>
        public const string CSV_EXTENSION = ".csv";

        /// <summary>
        /// Schedules whose name starts with the prefix (upper/lower case ignored), in name order.
        /// Left out: view templates, the revision schedules inside title blocks and the keynote legends
        /// (Revit creates them, they are not "real" schedules of the project).
        /// </summary>
        /// <param name="doc">The document.</param>
        /// <param name="prefix">e.g. "WV_". Empty = all schedules.</param>
        /// <returns>The schedules; empty list when none matches.</returns>
        public static List<ViewSchedule> GetSchedulesByPrefix(Document doc, string prefix)
        {
            var schedules = new List<ViewSchedule>();
            var collector = new FilteredElementCollector(doc).OfClass(typeof(ViewSchedule));

            foreach (ViewSchedule schedule in collector)
            {
                bool isRealSchedule =schedule.IsTemplate == false && schedule.IsTitleblockRevisionSchedule == false && schedule.IsInternalKeynoteSchedule == false;

                bool matchesPrefix =string.IsNullOrEmpty(prefix) == true
                    || schedule.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) == true;

                if (isRealSchedule == true && matchesPrefix == true)
                {
                    schedules.Add(schedule);
                }
            }

            schedules.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
            return schedules;
        }

        /// <summary>
        /// CSV options: comma between columns, text between double quotes (a comma inside a value does not
        /// break the columns), ONE header row, no title, no group headers/footers or blank lines
        /// (only the table data, ready for Excel / Power BI).
        /// </summary>
        /// <returns>The options for ExportSchedule.</returns>
        public static ViewScheduleExportOptions CreateCsvOptions()
        {
            var options = new ViewScheduleExportOptions();
            options.FieldDelimiter = ",";
            options.TextQualifier = ExportTextQualifier.DoubleQuote;
            options.ColumnHeaders = ExportColumnHeaders.OneRow;
            options.HeadersFootersBlanks = false;
            options.Title = false;

            return options;
        }

        /// <summary>
        /// Turns a schedule name into a valid file name: characters Windows does not accept
        /// (\ / : * ? " &lt; &gt; |) become "_".
        /// </summary>
        /// <param name="name">e.g. "WV_Area Schedule (Rentable)".</param>
        /// <returns>The safe name, without extension.</returns>
        public static string GetSafeFileName(string name)
        {
            var safeName = name;

            foreach (var invalidChar in Path.GetInvalidFileNameChars())
            {
                safeName = safeName.Replace(invalidChar, '_');
            }

            return safeName.Trim();
        }

        /// <summary>
        /// Exports one schedule to "&lt;folder&gt;\&lt;schedule name&gt;.csv".
        /// </summary>
        /// <param name="schedule">From GetSchedulesByPrefix.</param>
        /// <param name="folder">Output folder (in Design Automation: results\schedules).</param>
        /// <param name="options">From CreateCsvOptions.</param>
        /// <returns>The full path of the CSV file.</returns>
        public static string ExportSchedule(ViewSchedule schedule, string folder, ViewScheduleExportOptions options)
        {
            var fileName = GetSafeFileName(schedule.Name) + CSV_EXTENSION;
            var path = Path.Combine(folder, fileName);

            schedule.Export(folder, fileName, options);

            if (File.Exists(path) == false)
            {
                throw new FileNotFoundException("The CSV file was not created", path);
            }

            return path;
        }
    }
}
