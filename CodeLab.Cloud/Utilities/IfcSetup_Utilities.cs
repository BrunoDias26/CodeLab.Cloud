using System.Globalization;
using CodeLab.Cloud.General;

namespace CodeLab.Cloud.Utilities
{
    /// <summary>
    /// Saved IFC setups shipped inside the AppBundle (folder "IfcSetups" next to the DLL).
    /// Turns a setup into IFCExportOptions the same way the Revit "Export IFC" window does
    /// (Autodesk revit-ifc, IFCExportConfiguration.UpdateOptions): most keys go as AddOption(key, value),
    /// a few have their own field. Every option sent is written in the log, so the report shows what was used.
    /// </summary>
    public static class IfcSetup_Utilities
    {
        /// <summary>Folder of the setups, inside the AppBundle "Contents" folder (next to CodeLab.Cloud.dll).</summary>
        public const string SETUPS_FOLDER_NAME = "IfcSetups";

        #region Read

        /// <summary>
        /// Full path of the setups folder: next to the add-in DLL, not in the job folder.
        /// </summary>
        /// <returns>The folder path (it may not exist when the zip has no setups).</returns>
        public static string GetSetupsFolder()
        {
            var addinFolder = Path.GetDirectoryName(Globals.Assembly.Location);
            return Path.Combine(addinFolder, SETUPS_FOLDER_NAME);
        }

        /// <summary>
        /// Names of the setups shipped in the AppBundle (file names without ".json").
        /// Used in the error message when a setup name is wrong.
        /// </summary>
        /// <returns>The names, sorted; empty when there is no setups folder.</returns>
        public static List<string> GetSetupNames()
        {
            var names = new List<string>();
            var folder = GetSetupsFolder();

            if (Directory.Exists(folder) == false)
            {
                return names;
            }

            foreach (var path in Directory.GetFiles(folder, "*.json"))
            {
                names.Add(Path.GetFileNameWithoutExtension(path));
            }

            names.Sort(StringComparer.OrdinalIgnoreCase);
            return names;
        }

        /// <summary>
        /// Reads a setup by name.
        /// </summary>
        /// <param name="setupName">File name without ".json", e.g. "IFC Configuration - CTS Test_DC5 TFO".</param>
        /// <returns>The setup, or null when there is no file with that name.</returns>
        /// <exception cref="System.Runtime.Serialization.SerializationException">The file is not valid JSON.</exception>
        public static IfcSetup ReadIfcSetup(string setupName)
        {
            var path = Path.Combine(GetSetupsFolder(), setupName.Trim() + ".json");

            if (File.Exists(path) == false)
            {
                return null;
            }

            var setup = Json_Utilities.ReadFile<IfcSetup>(path);

            if (setup is null)
            {
                throw new InvalidDataException("The IFC setup file is empty: " + path);
            }

            return setup;
        }

        #endregion

        #region Apply

        /// <summary>
        /// Builds the IFC export options from a setup and writes each option in the log.
        /// The command decides the view before calling this (setup VisibleElementsOfCurrentView + params.json viewName).
        /// </summary>
        /// <param name="doc">The model (to check the setup phase).</param>
        /// <param name="setup">The setup read by ReadIfcSetup.</param>
        /// <param name="view">Only what this 3D view shows; null = the whole model.</param>
        /// <returns>The options, ready for IfcExport_Utilities.ExportIfc.</returns>
        /// <exception cref="ArgumentException">The setup has no valid IFCVersion.</exception>
        public static IFCExportOptions CreateOptions(Document doc, IfcSetup setup, View3D view)
        {
            var options = new IFCExportOptions();

            // 1. Schema: a number in the setup (e.g. 21), a Revit IFCVersion in the API
            options.FileVersion = GetIfcVersion(setup);
            Log.Info("IFC version: " + options.FileVersion + " (" + setup.IFCVersion + ")");

            // 2. View and phase: with a view, the exporter uses the phase of the view and ignores ActivePhaseId
            if (view is null)
            {
                AddPhase(doc, options, setup);
            }
            else
            {
                options.FilterViewId = view.Id;

                if (setup.ActivePhaseId.HasValue == true)
                {
                    Log.Info("ActivePhaseId ignored: exporting a view, the phase is the one of the view");
                }
            }

            // 3. File type: the command writes a plain .ifc (model.ifc)
            if (setup.IFCFileType.HasValue == true && setup.IFCFileType.Value != 0)
            {
                Log.Warning("IFCFileType " + setup.IFCFileType.Value + " ignored: CodeLab.Cloud always exports .ifc");
            }

            // 4. Options with their own field in IFCExportOptions
            if (setup.SpaceBoundaries.HasValue == true)
            {
                options.SpaceBoundaryLevel = setup.SpaceBoundaries.Value;
                Log.Info("SpaceBoundaries = " + setup.SpaceBoundaries.Value);
            }

            if (setup.SplitWallsAndColumns.HasValue == true)
            {
                options.WallAndColumnSplitting = setup.SplitWallsAndColumns.Value;
                Log.Info("SplitWallsAndColumns = " + ToText(setup.SplitWallsAndColumns.Value));
            }

            if (setup.ExportBaseQuantities.HasValue == true)
            {
                // The Revit window sends it both ways: as a field and as a named option
                options.ExportBaseQuantities = setup.ExportBaseQuantities.Value;
            }

            // 5. Blocks that the exporter reads as JSON text
            if (setup.ProjectAddress is null)
            {
                // Not in the setup: exporter default
            }
            else
            {
                AddOption(options, "ProjectAddress", Json_Utilities.ToJson(setup.ProjectAddress));
            }

            if (setup.ClassificationSettings is null)
            {
                // Not in the setup: exporter default
            }
            else
            {
                AddOption(options, "ClassificationSettings", Json_Utilities.ToJson(setup.ClassificationSettings));
            }

            // 6. Everything else: same name as the JSON key (null = not in the setup, not sent)
            AddOption(options, "ConfigName", setup.Name);
            AddOption(options, "ExchangeRequirement", setup.ExchangeRequirement);
            AddOption(options, "FacilityType", setup.FacilityType);
            AddOption(options, "FacilityPredefinedType", setup.FacilityPredefinedType);
            AddOption(options, "CategoryMapping", setup.CategoryMapping);
            AddOption(options, "IncludeSteelElements", setup.IncludeSteelElements);

            AddOption(options, "Export2DElements", setup.Export2DElements);
            AddOption(options, "ExportLinkedFiles", setup.ExportLinkedFiles);
            AddOption(options, "VisibleElementsOfCurrentView", setup.VisibleElementsOfCurrentView);
            AddOption(options, "ExportRoomsInView", setup.ExportRoomsInView);

            // Property sets: Revit 2024/2025 read them as named options.
            // Revit 2026+ reads them from the in-session IFCParameterTemplate and IGNORES these named options
            // (the 2026 cloud IFC came out with 0 property sets). #if is decided at compile time (Release.R26 → 2026).
#if REVIT2026_OR_GREATER
            SetParameterTemplate(doc, setup);
#else
            AddOption(options, "ExportInternalRevitPropertySets", setup.ExportInternalRevitPropertySets);
            AddOption(options, "ExportIFCCommonPropertySets", setup.ExportIFCCommonPropertySets);
            AddOption(options, "ExportBaseQuantities", setup.ExportBaseQuantities);
            AddOption(options, "ExportMaterialPsets", setup.ExportMaterialPsets);
            AddOption(options, "ExportSchedulesAsPsets", setup.ExportSchedulesAsPsets);
#endif
            AddOption(options, "ExportCeilingGrids", setup.ExportCeilingGrids);
            AddOption(options, "ExportSpecificSchedules", setup.ExportSpecificSchedules);
            AddOption(options, "ExportUserDefinedPsets", setup.ExportUserDefinedPsets);
            AddOption(options, "ExportUserDefinedPsetsFileName", setup.ExportUserDefinedPsetsFileName);
            AddOption(options, "UseTypePropertiesInInstacePSets", setup.UseTypePropertiesInInstacePSets);
            AddOption(options, "ExportUserDefinedParameterMapping", setup.ExportUserDefinedParameterMapping);
            AddOption(options, "ExportUserDefinedParameterMappingFileName", setup.ExportUserDefinedParameterMappingFileName);

            AddOption(options, "TessellationLevelOfDetail", setup.TessellationLevelOfDetail);
            AddOption(options, "ExportPartsAsBuildingElements", setup.ExportPartsAsBuildingElements);
            AddOption(options, "ExportSolidModelRep", setup.ExportSolidModelRep);
            AddOption(options, "UseActiveViewGeometry", setup.UseActiveViewGeometry);
            AddOption(options, "UseFamilyAndTypeNameForReference", setup.UseFamilyAndTypeNameForReference);
            AddOption(options, "Use2DRoomBoundaryForVolume", setup.Use2DRoomBoundaryForVolume);
            AddOption(options, "IncludeSiteElevation", setup.IncludeSiteElevation);
            AddOption(options, "StoreIFCGUID", setup.StoreIFCGUID);
            AddOption(options, "ExportBoundingBox", setup.ExportBoundingBox);
            AddOption(options, "UseOnlyTriangulation", setup.UseOnlyTriangulation);
            AddOption(options, "UseTypeNameOnlyForIfcType", setup.UseTypeNameOnlyForIfcType);
            AddOption(options, "ExportHostAsSingleEntity", setup.ExportHostAsSingleEntity);
            AddOption(options, "OwnerHistoryLastModified", setup.OwnerHistoryLastModified);
            AddOption(options, "ExportBarsInUniformSetsAsSeparateIFCEntities", setup.ExportBarsInUniformSetsAsSeparateIFCEntities);
            AddOption(options, "UseVisibleRevitNameAsEntityName", setup.UseVisibleRevitNameAsEntityName);
            AddOption(options, "ExcludeFilter", setup.ExcludeFilter);

            AddOption(options, "SelectedSite", setup.SelectedSite);
            AddOption(options, "SitePlacement", setup.SitePlacement);
            AddOption(options, "GeoRefCRSName", setup.GeoRefCRSName);
            AddOption(options, "GeoRefCRSDesc", setup.GeoRefCRSDesc);
            AddOption(options, "GeoRefEPSGCode", setup.GeoRefEPSGCode);
            AddOption(options, "GeoRefGeodeticDatum", setup.GeoRefGeodeticDatum);
            AddOption(options, "GeoRefMapUnit", setup.GeoRefMapUnit);

            AddOption(options, "COBieCompanyInfo", setup.COBieCompanyInfo);
            AddOption(options, "COBieProjectInfo", setup.COBieProjectInfo);

            return options;
        }

        /// <summary>
        /// The Revit IFCVersion of the setup (e.g. 21 → IFC2x3CV2).
        /// </summary>
        /// <param name="setup">The setup.</param>
        /// <returns>The IFCVersion for IFCExportOptions.FileVersion.</returns>
        /// <exception cref="ArgumentException">IFCVersion missing or unknown to this Revit.</exception>
        public static IFCVersion GetIfcVersion(IfcSetup setup)
        {
            if (setup.IFCVersion.HasValue == false)
            {
                throw new ArgumentException("The IFC setup has no IFCVersion");
            }

            if (Enum.IsDefined(typeof(IFCVersion), setup.IFCVersion.Value) == false)
            {
                throw new ArgumentException("Unknown IFCVersion " + setup.IFCVersion.Value + " in the IFC setup");
            }

            return (IFCVersion)setup.IFCVersion.Value;
        }

        #endregion

        #region Helpers

        // The setup phase is an ElementId of the model where the setup was saved: only send it if it is a phase here
        private static void AddPhase(Document doc, IFCExportOptions options, IfcSetup setup)
        {
            if (setup.ActivePhaseId.HasValue == false)
            {
                return;
            }

            var phase = doc.GetElement(new ElementId(setup.ActivePhaseId.Value)) as Phase;

            if (phase is null)
            {
                Log.Warning("ActivePhaseId " + setup.ActivePhaseId.Value + " is not a phase in this model: ignored (exporter default)");
            }
            else
            {
                AddOption(options, "ActivePhaseId", setup.ActivePhaseId.Value.ToString(CultureInfo.InvariantCulture));
                Log.Info("Phase: " + phase.Name);
            }
        }

#if REVIT2026_OR_GREATER
        // Revit 2026+: the property set switches live in the in-session IFCParameterTemplate of the document
        // (same as Autodesk revit-ifc, IFCExportConfiguration.UpdateParameterTemplate).
        // Null = not in the setup: the template keeps its default. The log shows the value the exporter will use.
        private static void SetParameterTemplate(Document doc, IfcSetup setup)
        {
            var template = IFCParameterTemplate.GetOrCreateInSessionTemplate(doc);

            if (setup.ExportInternalRevitPropertySets.HasValue == true)
            {
                template.ExportRevitElementParameters = setup.ExportInternalRevitPropertySets.Value;
            }

            if (setup.ExportIFCCommonPropertySets.HasValue == true)
            {
                template.ExportIFCCommonPropertySets = setup.ExportIFCCommonPropertySets.Value;
            }

            if (setup.ExportBaseQuantities.HasValue == true)
            {
                template.ExportIFCBaseQuantities = setup.ExportBaseQuantities.Value;
            }

            if (setup.ExportMaterialPsets.HasValue == true)
            {
                template.ExportRevitMaterialParameters = setup.ExportMaterialPsets.Value;
            }

            if (setup.ExportSchedulesAsPsets.HasValue == true)
            {
                template.ExportRevitSchedules = setup.ExportSchedulesAsPsets.Value;
            }

            Log.Info("Property sets (Revit 2026+, IFCParameterTemplate):");
            Log.Info("ExportInternalRevitPropertySets = " + ToText(template.ExportRevitElementParameters) + " (ExportRevitElementParameters)");
            Log.Info("ExportIFCCommonPropertySets = " + ToText(template.ExportIFCCommonPropertySets));
            Log.Info("ExportBaseQuantities = " + ToText(template.ExportIFCBaseQuantities) + " (ExportIFCBaseQuantities)");
            Log.Info("ExportMaterialPsets = " + ToText(template.ExportRevitMaterialParameters) + " (ExportRevitMaterialParameters)");
            Log.Info("ExportSchedulesAsPsets = " + ToText(template.ExportRevitSchedules) + " (ExportRevitSchedules)");
        }
#endif

        // Sends one named option and writes it in the log. Null = not in the setup: nothing is sent.
        private static void AddOption(IFCExportOptions options, string name, string value)
        {
            if (value is null)
            {
                return;
            }

            options.AddOption(name, value);
            Log.Info(name + " = " + value);
        }

        private static void AddOption(IFCExportOptions options, string name, bool? value)
        {
            if (value.HasValue == false)
            {
                return;
            }

            AddOption(options, name, ToText(value.Value));
        }

        private static void AddOption(IFCExportOptions options, string name, int? value)
        {
            if (value.HasValue == false)
            {
                return;
            }

            AddOption(options, name, value.Value.ToString(CultureInfo.InvariantCulture));
        }

        // Numbers always with "." (0.25): the exporter reads them with the engine culture (en-US in the cloud)
        private static void AddOption(IFCExportOptions options, string name, double? value)
        {
            if (value.HasValue == false)
            {
                return;
            }

            AddOption(options, name, value.Value.ToString(CultureInfo.InvariantCulture));
        }

        private static string ToText(bool value)
        {
            if (value == true)
            {
                return "true";
            }
            else
            {
                return "false";
            }
        }

        #endregion
    }
}
