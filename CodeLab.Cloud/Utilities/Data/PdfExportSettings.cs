using System.Runtime.Serialization;

namespace CodeLab.Cloud.Utilities
{
    /// <summary>
    /// The PDF print choices (the "pdf" block of params.json): what someone would pick in the Revit
    /// "Export PDF" window. Data only: PdfExport_Utilities turns it into sheets + PDFExportOptions.
    /// Both names must already exist in the model (Design Automation has no printers: the saved
    /// PDF export setup replaces the Print Setup of a printer like Bluebeam PDF).
    /// </summary>
    [DataContract]
    public class PdfExportSettings
    {
        /// <summary>Print set (View/Sheet Set) saved in the model, e.g. "Arch - All Sheets".</summary>
        [DataMember(Name = "sheetSet")]
        public string SheetSet { get; set; } = "";

        /// <summary>PDF export setup saved in the model, e.g. "PRINT SET".</summary>
        [DataMember(Name = "setup")]
        public string Setup { get; set; } = "";
    }
}
