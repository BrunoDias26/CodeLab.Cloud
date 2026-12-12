using System.Runtime.Serialization;

namespace CodeLab.Cloud.Utilities
{
    /// <summary>
    /// The answers of a job: what the WorkItem sends in params.json. It holds DATA only (the user's choices);
    /// the commands are the ones that act on it. Cloud version of an already answered CodeLab form.
    /// One block per command, e.g.:
    /// {"commands": ["PrintSheets", "ExportIfc"],
    ///  "pdf": {"sheetSet": "Arch - All Sheets", "setup": "PRINT SET"},
    ///  "ifc": {"setup": "IFC Configuration - Test", "viewName": "3D - Bruno Dias"}}
    /// One command only can still use the old form: {"command": "ExportIfc", "ifc": {...}}
    /// [DataContract] / [DataMember] tell the JSON reader which property matches which JSON field.
    /// </summary>
    [DataContract]
    public class JobParams
    {
        /// <summary>
        /// Commands to run, in this order, on the same opened model, e.g. ["PrintSheets", "ExportIfc"].
        /// A command that changes the model (DeleteWalls) changes it for the next ones too.
        /// When filled, "command" is ignored.
        /// </summary>
        [DataMember(Name = "commands")]
        public List<string> Commands { get; set; } = new List<string>();

        /// <summary>One command only (old form, before "commands"), e.g. "ExportIfc".</summary>
        [DataMember(Name = "command")]
        public string Command { get; set; } = "";

        /// <summary>Options of the ExportIfc command (the "ifc" block of params.json).</summary>
        [DataMember(Name = "ifc")]
        public IfcExportSettings Ifc { get; set; } = new IfcExportSettings();

        /// <summary>Options of the PrintSheets command (the "pdf" block of params.json).</summary>
        [DataMember(Name = "pdf")]
        public PdfExportSettings Pdf { get; set; } = new PdfExportSettings();

        /// <summary>Options of the ExportSchedules command (the "schedules" block of params.json).</summary>
        [DataMember(Name = "schedules")]
        public ScheduleExportSettings Schedules { get; set; } = new ScheduleExportSettings();
    }
}
