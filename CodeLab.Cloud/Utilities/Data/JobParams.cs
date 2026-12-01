using System.Runtime.Serialization;

namespace CodeLab.Cloud.Utilities
{
    /// <summary>
    /// The answers of a job: what the WorkItem sends in params.json. It holds DATA only (the user's choices);
    /// the commands are the ones that act on it. Cloud version of an already answered CodeLab form.
    /// One block per command, e.g.:
    /// {"command": "ExportIfc", "ifc": {"version": "IFC4", "viewName": "IFC Export"}}
    /// [DataContract] / [DataMember] tell the JSON reader which property matches which JSON field.
    /// </summary>
    [DataContract]
    public class JobParams
    {
        /// <summary>Command to run, e.g. "DeleteWalls" or "ExportIfc".</summary>
        [DataMember(Name = "command")]
        public string Command { get; set; } = "";

        /// <summary>Options of the ExportIfc command (the "ifc" block of params.json).</summary>
        [DataMember(Name = "ifc")]
        public IfcExportSettings Ifc { get; set; } = new IfcExportSettings();
    }
}
