using System.Globalization;
using CodeLab.Cloud.General;
using CodeLab.Cloud.Utilities;

namespace CodeLab.Cloud.Commands
{
    /// <summary>
    /// Exports the input model to IFC (result.ifc). The model itself is not changed.
    /// Options come from the "ifc" block of params.json:
    /// - with "setup": a saved IFC setup shipped in the AppBundle defines everything ("version" is ignored);
    /// - without "setup": IFC version + optional 3D view, everything else is the exporter default.
    /// Activity: inputs "rvtFile" (input.rvt) and "params" (params.json) → output "result" (localName result.ifc).
    /// </summary>
    public static class ExportIfc_Command
    {
        /// <summary>Name used by the router (the "command" of params.json) and shown in the log.</summary>
        public const string COMMAND_NAME = "ExportIfc";

        /// <summary>Output file: must match the "localName" of the Activity output.</summary>
        public const string RESULT_FILE_NAME = "result.ifc";

        /// <summary>
        /// Runs the command on the input model.
        /// </summary>
        /// <param name="doc">The input model, already opened by Design Automation.</param>
        /// <param name="jobParams">The params.json answers (null = all defaults).</param>
        /// <returns>Success with the IFC version, or failure with the reason.</returns>
        public static CommandResult Execute(Document doc, JobParams jobParams)
        {
            // 1. Choices: defaults when params.json says nothing
            var settings = new IfcExportSettings();

            if (jobParams is null)
            {
                // No params.json: all defaults
            }
            else
            {
                settings = jobParams.Ifc;
            }

            // 2. Saved setup (optional): it decides the version and whether a view is used
            IfcSetup setup = null;
            bool useView;

            if (string.IsNullOrWhiteSpace(settings.Setup) == true)
            {
                Log.Info("No setup in params.json: IFC version + view, exporter defaults for the rest");
                useView = string.IsNullOrWhiteSpace(settings.ViewName) == false;
            }
            else
            {
                setup = IfcSetup_Utilities.ReadIfcSetup(settings.Setup);

                if (setup is null)
                {
                    return CommandResult.Failure("IFC setup not found: '" + settings.Setup + "'. Setups in the AppBundle: "
                        + GetSetupList());
                }

                Log.Info("Setup: " + settings.Setup);

                if (string.IsNullOrWhiteSpace(settings.Version) == false)
                {
                    Log.Warning("\"version\" of params.json ignored: the setup defines the IFC version");
                }

                useView = setup.VisibleElementsOfCurrentView == true;

                if (useView == true && string.IsNullOrWhiteSpace(settings.ViewName) == true)
                {
                    return CommandResult.Failure("The setup exports the visible elements of a view: set \"viewName\" in params.json");
                }

                if (useView == false && string.IsNullOrWhiteSpace(settings.ViewName) == false)
                {
                    Log.Warning("The setup exports the whole model: \"viewName\" ignored");
                }
            }

            // 3. View: a wrong name is an error, not a silent "whole model" export
            View3D view = null;

            if (useView == false)
            {
                Log.Info("Exporting the whole model");
            }
            else
            {
                view = View_Utilities.Get3DViewByName(doc, settings.ViewName);

                if (view is null)
                {
                    return CommandResult.Failure("3D view not found: '" + settings.ViewName + "'");
                }

                Log.Info("View: " + view.Name);
            }

            // 4. Options: from the setup, or version + view only
            IFCExportOptions options;
            string versionText;

            if (setup is null)
            {
                versionText = settings.Version;
                if (string.IsNullOrWhiteSpace(versionText) == true)
                {
                    versionText = IfcExport_Utilities.DEFAULT_IFC_VERSION;
                }
                Log.Info("IFC version: " + versionText);

                options = IfcExport_Utilities.CreateOptions(versionText, view);
            }
            else
            {
                options = IfcSetup_Utilities.CreateOptions(doc, setup, view);
                versionText = options.FileVersion.ToString();
            }

            // 5. Transaction: the IFC export changes the model temporarily, so it needs one;
            //    RollBack undoes those changes (the .ifc file is already written and stays)
            string path;

            using (var t = new Transaction(doc, "CodeLab.Cloud: Export IFC"))
            {
                t.Start();
                path = IfcExport_Utilities.ExportIfc(doc, Globals.WorkingDirectory, RESULT_FILE_NAME, options);
                t.RollBack();
            }

            // 6. Inform
            var sizeMegabytes = new FileInfo(path).Length / 1048576.0;
            Log.Info(RESULT_FILE_NAME + " saved (" + sizeMegabytes.ToString("0.00", CultureInfo.InvariantCulture) + " MB)");

            return CommandResult.Success("IFC exported (" + versionText + ")");
        }

        // "a, b, c" or "(none)": shown when the setup name of params.json is wrong
        private static string GetSetupList()
        {
            var names = IfcSetup_Utilities.GetSetupNames();

            if (names.Count == 0)
            {
                return "(none)";
            }
            else
            {
                return string.Join(", ", names);
            }
        }
    }
}
