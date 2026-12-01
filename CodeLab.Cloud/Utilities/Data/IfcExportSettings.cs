using System.Runtime.Serialization;

namespace CodeLab.Cloud.Utilities
{
    /// <summary>
    /// The IFC export choices (the "ifc" block of params.json): what someone would pick in the Revit
    /// "Export IFC" window. Data only: IfcExport_Utilities / IfcSetup_Utilities turn it into IFCExportOptions.
    /// With "setup", the saved IFC setup (a JSON inside the AppBundle) defines everything: "version" is ignored.
    /// </summary>
    [DataContract]
    public class IfcExportSettings
    {
        /// <summary>
        /// Name of a saved IFC setup shipped in the AppBundle (IfcSetups folder, file name without ".json"),
        /// e.g. "IFC Configuration - CTS Test_DC5 TFO". Empty = no setup (version + view only).
        /// </summary>
        [DataMember(Name = "setup")]
        public string Setup { get; set; } = "";

        /// <summary>IFC schema, e.g. "IFC2x3" or "IFC4". Empty = IfcExport_Utilities.DEFAULT_IFC_VERSION. Ignored with a setup.</summary>
        [DataMember(Name = "version")]
        public string Version { get; set; } = "";

        /// <summary>3D view to export (only what it shows). Empty = whole model.</summary>
        [DataMember(Name = "viewName")]
        public string ViewName { get; set; } = "";
    }
}
