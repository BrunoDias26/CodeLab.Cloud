using System.Globalization;
using CodeLab.Cloud.General;
using CodeLab.Cloud.Utilities;

namespace CodeLab.Cloud.Commands
{
    /// <summary>
    /// Exports schedules to CSV, one file per schedule, in results\schedules (goes to the result zip).
    /// The model itself is not changed. The "schedules" block of params.json chooses them by name:
    /// {"commands": ["ExportSchedules"], "schedules": {"prefix": "WV_"}}
    /// A schedule that fails is logged as a warning and the others go on.
    /// </summary>
    public static class ExportSchedules_Command
    {
        /// <summary>Name used by the router (the "commands" of params.json) and shown in the log.</summary>
        public const string COMMAND_NAME = "ExportSchedules";

        /// <summary>Subfolder of the results folder where the CSV files go.</summary>
        public const string RESULT_FOLDER_NAME = "schedules";

        /// <summary>
        /// Runs the command on the input model.
        /// </summary>
        /// <param name="doc">The input model, already opened by Design Automation.</param>
        /// <param name="jobParams">The params.json answers (null = all schedules).</param>
        /// <returns>Success with the number of exported schedules, or failure with the reason.</returns>
        public static CommandResult Execute(Document doc, JobParams jobParams)
        {
            // 1. Choices: the prefix of the schedule names
            var settings = new ScheduleExportSettings();

            if (jobParams is null)
            {
                // No params.json: all schedules
            }
            else
            {
                settings = jobParams.Schedules;
            }

            var prefix = settings.Prefix.Trim();

            if (prefix == "")
            {
                Log.Warning("No \"schedules.prefix\" in params.json: exporting ALL schedules");
            }
            else
            {
                Log.Info("Prefix: " + prefix);
            }

            // 2. Schedules
            var schedules = ScheduleExport_Utilities.GetSchedulesByPrefix(doc, prefix);

            if (schedules.Count == 0)
            {
                return CommandResult.Failure("No schedule starts with '" + prefix + "'");
            }

            Log.Info(schedules.Count + " schedules found");

            // 3. Export: one CSV per schedule; a failure is a warning, the others go on
            var folder = Path.Combine(Globals.ResultsDirectory, RESULT_FOLDER_NAME);
            Directory.CreateDirectory(folder);

            var options = ScheduleExport_Utilities.CreateCsvOptions();
            var exportedCount = 0;
            var failedCount = 0;

            foreach (var schedule in schedules)
            {
                try
                {
                    var path = ScheduleExport_Utilities.ExportSchedule(schedule, folder, options);
                    var sizeKilobytes = new FileInfo(path).Length / 1024.0;

                    Log.Info(Path.GetFileName(path) + " (" + sizeKilobytes.ToString("0.0", CultureInfo.InvariantCulture) + " KB)");
                    exportedCount = exportedCount + 1;
                }
                catch (Exception ex)
                {
                    Log.Warning(schedule.Name + " not exported: " + ex.Message);
                    failedCount = failedCount + 1;
                }
            }

            // 4. Inform
            if (exportedCount == 0)
            {
                return CommandResult.Failure("No schedule could be exported (" + failedCount + " failed)");
            }
            else if (failedCount > 0)
            {
                return CommandResult.Success(exportedCount + " of " + schedules.Count + " schedules exported to CSV ("
                    + failedCount + " failed, see the warnings)");
            }
            else
            {
                return CommandResult.Success(exportedCount + " schedules exported to CSV");
            }
        }
    }
}
