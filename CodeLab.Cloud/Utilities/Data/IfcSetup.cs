using System.Runtime.Serialization;

namespace CodeLab.Cloud.Utilities
{
    /// <summary>
    /// A saved IFC export setup: the JSON that the Revit "Export IFC" window saves (Modify Setup → save).
    /// Data only: IfcSetup_Utilities turns it into IFCExportOptions.
    /// The property names are the JSON keys, which are also the option names of the Autodesk IFC exporter
    /// (revit-ifc, IFCExportConfiguration.UpdateOptions). Numbers and booleans are nullable:
    /// a key missing in the JSON stays null and is not sent (the exporter then uses its default).
    /// </summary>
    [DataContract]
    public class IfcSetup
    {
        #region Identity and schema

        [DataMember(Name = "Name")]
        public string Name { get; set; }

        /// <summary>Revit IFCVersion as a number, e.g. 21 = IFC2x3 Coordination View 2.0.</summary>
        [DataMember(Name = "IFCVersion")]
        public int? IFCVersion { get; set; }

        [DataMember(Name = "ExchangeRequirement")]
        public int? ExchangeRequirement { get; set; }

        [DataMember(Name = "FacilityType")]
        public int? FacilityType { get; set; }

        [DataMember(Name = "FacilityPredefinedType")]
        public string FacilityPredefinedType { get; set; }

        [DataMember(Name = "CategoryMapping")]
        public string CategoryMapping { get; set; }

        /// <summary>0 = .ifc. CodeLab.Cloud always exports .ifc (other values are ignored with a warning).</summary>
        [DataMember(Name = "IFCFileType")]
        public int? IFCFileType { get; set; }

        /// <summary>ElementId of a phase IN THE MODEL WHERE THE SETUP WAS SAVED. Ignored when exporting a view.</summary>
        [DataMember(Name = "ActivePhaseId")]
        public long? ActivePhaseId { get; set; }

        #endregion

        #region General

        [DataMember(Name = "SpaceBoundaries")]
        public int? SpaceBoundaries { get; set; }

        [DataMember(Name = "SplitWallsAndColumns")]
        public bool? SplitWallsAndColumns { get; set; }

        [DataMember(Name = "IncludeSteelElements")]
        public bool? IncludeSteelElements { get; set; }

        [DataMember(Name = "ProjectAddress")]
        public IfcSetupProjectAddress ProjectAddress { get; set; }

        #endregion

        #region Additional content

        [DataMember(Name = "Export2DElements")]
        public bool? Export2DElements { get; set; }

        [DataMember(Name = "ExportLinkedFiles")]
        public int? ExportLinkedFiles { get; set; }

        /// <summary>True = only what the view of params.json ("viewName") shows.</summary>
        [DataMember(Name = "VisibleElementsOfCurrentView")]
        public bool? VisibleElementsOfCurrentView { get; set; }

        [DataMember(Name = "ExportRoomsInView")]
        public bool? ExportRoomsInView { get; set; }

        #endregion

        #region Property sets

        [DataMember(Name = "ExportInternalRevitPropertySets")]
        public bool? ExportInternalRevitPropertySets { get; set; }

        [DataMember(Name = "ExportIFCCommonPropertySets")]
        public bool? ExportIFCCommonPropertySets { get; set; }

        [DataMember(Name = "ExportBaseQuantities")]
        public bool? ExportBaseQuantities { get; set; }

        [DataMember(Name = "ExportCeilingGrids")]
        public bool? ExportCeilingGrids { get; set; }

        [DataMember(Name = "ExportMaterialPsets")]
        public bool? ExportMaterialPsets { get; set; }

        [DataMember(Name = "ExportSchedulesAsPsets")]
        public bool? ExportSchedulesAsPsets { get; set; }

        [DataMember(Name = "ExportSpecificSchedules")]
        public bool? ExportSpecificSchedules { get; set; }

        [DataMember(Name = "ExportUserDefinedPsets")]
        public bool? ExportUserDefinedPsets { get; set; }

        [DataMember(Name = "ExportUserDefinedPsetsFileName")]
        public string ExportUserDefinedPsetsFileName { get; set; }

        /// <summary>"Instace" (sic): this is the exact key written by Revit.</summary>
        [DataMember(Name = "UseTypePropertiesInInstacePSets")]
        public bool? UseTypePropertiesInInstacePSets { get; set; }

        [DataMember(Name = "ExportUserDefinedParameterMapping")]
        public bool? ExportUserDefinedParameterMapping { get; set; }

        [DataMember(Name = "ExportUserDefinedParameterMappingFileName")]
        public string ExportUserDefinedParameterMappingFileName { get; set; }

        [DataMember(Name = "ClassificationSettings")]
        public IfcSetupClassification ClassificationSettings { get; set; }

        #endregion

        #region Level of detail and advanced

        /// <summary>0.25 Extra Low · 0.5 Low · 0.75 Medium · 1 High.</summary>
        [DataMember(Name = "TessellationLevelOfDetail")]
        public double? TessellationLevelOfDetail { get; set; }

        [DataMember(Name = "ExportPartsAsBuildingElements")]
        public bool? ExportPartsAsBuildingElements { get; set; }

        [DataMember(Name = "ExportSolidModelRep")]
        public bool? ExportSolidModelRep { get; set; }

        [DataMember(Name = "UseActiveViewGeometry")]
        public bool? UseActiveViewGeometry { get; set; }

        [DataMember(Name = "UseFamilyAndTypeNameForReference")]
        public bool? UseFamilyAndTypeNameForReference { get; set; }

        [DataMember(Name = "Use2DRoomBoundaryForVolume")]
        public bool? Use2DRoomBoundaryForVolume { get; set; }

        [DataMember(Name = "IncludeSiteElevation")]
        public bool? IncludeSiteElevation { get; set; }

        [DataMember(Name = "StoreIFCGUID")]
        public bool? StoreIFCGUID { get; set; }

        [DataMember(Name = "ExportBoundingBox")]
        public bool? ExportBoundingBox { get; set; }

        [DataMember(Name = "UseOnlyTriangulation")]
        public bool? UseOnlyTriangulation { get; set; }

        [DataMember(Name = "UseTypeNameOnlyForIfcType")]
        public bool? UseTypeNameOnlyForIfcType { get; set; }

        [DataMember(Name = "ExportHostAsSingleEntity")]
        public bool? ExportHostAsSingleEntity { get; set; }

        [DataMember(Name = "OwnerHistoryLastModified")]
        public bool? OwnerHistoryLastModified { get; set; }

        [DataMember(Name = "ExportBarsInUniformSetsAsSeparateIFCEntities")]
        public bool? ExportBarsInUniformSetsAsSeparateIFCEntities { get; set; }

        [DataMember(Name = "UseVisibleRevitNameAsEntityName")]
        public bool? UseVisibleRevitNameAsEntityName { get; set; }

        [DataMember(Name = "ExcludeFilter")]
        public string ExcludeFilter { get; set; }

        #endregion

        #region Location (site and georeference)

        [DataMember(Name = "SelectedSite")]
        public string SelectedSite { get; set; }

        [DataMember(Name = "SitePlacement")]
        public int? SitePlacement { get; set; }

        [DataMember(Name = "GeoRefCRSName")]
        public string GeoRefCRSName { get; set; }

        [DataMember(Name = "GeoRefCRSDesc")]
        public string GeoRefCRSDesc { get; set; }

        [DataMember(Name = "GeoRefEPSGCode")]
        public string GeoRefEPSGCode { get; set; }

        [DataMember(Name = "GeoRefGeodeticDatum")]
        public string GeoRefGeodeticDatum { get; set; }

        [DataMember(Name = "GeoRefMapUnit")]
        public string GeoRefMapUnit { get; set; }

        #endregion

        #region COBie

        /// <summary>JSON text inside the JSON (as saved by Revit): sent as is.</summary>
        [DataMember(Name = "COBieCompanyInfo")]
        public string COBieCompanyInfo { get; set; }

        /// <summary>JSON text inside the JSON (as saved by Revit): sent as is.</summary>
        [DataMember(Name = "COBieProjectInfo")]
        public string COBieProjectInfo { get; set; }

        #endregion
    }

    /// <summary>The "ProjectAddress" block of the setup. The exporter receives it back as JSON text.</summary>
    [DataContract]
    public class IfcSetupProjectAddress
    {
        [DataMember(Name = "UpdateProjectInformation")]
        public bool? UpdateProjectInformation { get; set; }

        [DataMember(Name = "AssignAddressToSite")]
        public bool? AssignAddressToSite { get; set; }

        [DataMember(Name = "AssignAddressToBuilding")]
        public bool? AssignAddressToBuilding { get; set; }
    }

    /// <summary>The "ClassificationSettings" block of the setup. The exporter receives it back as JSON text.</summary>
    [DataContract]
    public class IfcSetupClassification
    {
        [DataMember(Name = "ClassificationName")]
        public string ClassificationName { get; set; }

        [DataMember(Name = "ClassificationEdition")]
        public string ClassificationEdition { get; set; }

        [DataMember(Name = "ClassificationSource")]
        public string ClassificationSource { get; set; }

        /// <summary>Kept as text ("/Date(...)/", the Microsoft JSON date format): it goes back to the exporter unchanged.</summary>
        [DataMember(Name = "ClassificationEditionDate")]
        public string ClassificationEditionDate { get; set; }

        [DataMember(Name = "ClassificationLocation")]
        public string ClassificationLocation { get; set; }

        [DataMember(Name = "ClassificationFieldName")]
        public string ClassificationFieldName { get; set; }
    }
}
