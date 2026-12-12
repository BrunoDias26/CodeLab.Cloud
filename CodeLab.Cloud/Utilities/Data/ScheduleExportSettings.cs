using System.Runtime.Serialization;

namespace CodeLab.Cloud.Utilities
{
    /// <summary>
    /// The schedule export choices (the "schedules" block of params.json), e.g. {"prefix": "WV_"}.
    /// Data only: ScheduleExport_Utilities finds the schedules and writes one CSV per schedule.
    /// </summary>
    [DataContract]
    public class ScheduleExportSettings
    {
        /// <summary>
        /// Only schedules whose name starts with this text (upper/lower case ignored), e.g. "WV_".
        /// Empty = ALL schedules of the model (a warning goes to the log).
        /// </summary>
        [DataMember(Name = "prefix")]
        public string Prefix { get; set; } = "";
    }
}
