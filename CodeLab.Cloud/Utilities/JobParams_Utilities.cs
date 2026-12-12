using CodeLab.Cloud.General;

namespace CodeLab.Cloud.Utilities
{
    /// <summary>
    /// Reads the job answers that the WorkItem sends (params.json) into a JobParams.
    /// </summary>
    public static class JobParams_Utilities
    {
        /// <summary>File name of the params input: must match the "localName" of the Activity parameter.</summary>
        public const string PARAMS_FILE_NAME = "params.json";

        /// <summary>
        /// Reads params.json from the job folder.
        /// Returns null when the file does not exist (an Activity without a "params" input, e.g. DeleteWalls2024 v1).
        /// Throws when the file exists but is not valid JSON: the router catches it and writes it in the log.
        /// </summary>
        /// <returns>The job params (never with null fields), or null when there is no params.json.</returns>
        public static JobParams ReadJobParams()
        {
            var path = Path.Combine(Globals.WorkingDirectory, PARAMS_FILE_NAME);

            if (File.Exists(path) == false)
            {
                return null;
            }

            // Design Automation saves inline params ("data:" url) as 'Unicode' (UTF-16 with BOM):
            // Json_Utilities reads both UTF-8 and UTF-16
            var jobParams = Json_Utilities.ReadFile<JobParams>(path);

            if (jobParams is null)
            {
                jobParams = new JobParams();
            }

            // The JSON reader skips the "= ..." initializers: blocks and fields missing in the JSON come as null
            if (jobParams.Commands is null) { jobParams.Commands = new List<string>(); }
            if (jobParams.Command is null) { jobParams.Command = ""; }
            if (jobParams.Ifc is null) { jobParams.Ifc = new IfcExportSettings(); }
            if (jobParams.Ifc.Version is null) { jobParams.Ifc.Version = ""; }
            if (jobParams.Ifc.ViewName is null) { jobParams.Ifc.ViewName = ""; }
            if (jobParams.Ifc.Setup is null) { jobParams.Ifc.Setup = ""; }
            if (jobParams.Pdf is null) { jobParams.Pdf = new PdfExportSettings(); }
            if (jobParams.Pdf.SheetSet is null) { jobParams.Pdf.SheetSet = ""; }
            if (jobParams.Pdf.Setup is null) { jobParams.Pdf.Setup = ""; }
            if (jobParams.Schedules is null) { jobParams.Schedules = new ScheduleExportSettings(); }
            if (jobParams.Schedules.Prefix is null) { jobParams.Schedules.Prefix = ""; }

            return jobParams;
        }
    }
}
