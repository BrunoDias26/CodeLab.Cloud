using CodeLab.Cloud.Commands;
using CodeLab.Cloud.Utilities;
using DesignAutomationFramework;

namespace CodeLab.Cloud.General
{
    /// <summary>
    /// Decides which command runs and wraps it with the first/last log lines and error handling.
    /// Cloud version of the CodeLab Ribbon + Availability: there is no button, so the router "clicks" for the user.
    /// The command comes from the "command" of params.json; without params.json (Activities created before v2,
    /// e.g. DeleteWalls2024), it runs DeleteWalls.
    /// </summary>
    public static class CommandRouter
    {
        /// <summary>
        /// Reads params.json, checks the input, runs the command and writes the START and DONE/FAIL lines.
        /// </summary>
        /// <param name="data">What Design Automation gives the add-in: the opened model, its path, the Revit app.</param>
        /// <returns>True when the command succeeded (becomes e.Succeeded, the WorkItem "success").</returns>
        public static bool Run(DesignAutomationData data)
        {
            // 1. The job answers (params.json) say which command runs
            JobParams jobParams = null;
            var paramsError = "";

            try
            {
                jobParams = JobParams_Utilities.ReadJobParams();
            }
            catch (Exception ex)
            {
                // Logged right after START, so the error line shows the command context
                paramsError = ex.Message;
            }

            var commandName = GetCommandName(jobParams);

            if (paramsError != "")
            {
                // Unreadable params.json: the command is unknown, not the DeleteWalls default
                commandName = "-";
            }

            Log.Start(commandName, "Revit " + Globals.RevitVersion + " | " + Globals.AddinName + " " + Globals.AddinVersionNumber);

            if (paramsError != "")
            {
                Log.Failed("Invalid " + JobParams_Utilities.PARAMS_FILE_NAME + ": " + paramsError);
                return false;
            }

            if (jobParams is null)
            {
                Log.Warning("No " + JobParams_Utilities.PARAMS_FILE_NAME + ": running " + commandName + " (Activity without a params input)");
            }

            // 2. Guard clauses: the "availability" of the cloud
            if (data is null)
            {
                Log.Failed("No Design Automation data");
                return false;
            }

            var doc = data.RevitDoc;

            if (doc is null)
            {
                Log.Failed("The input model could not be opened: " + data.FilePath);
                return false;
            }

            if (doc.IsFamilyDocument == true)
            {
                Log.Failed("The input is a family, not a project");
                return false;
            }

            Log.Info("Model: " + Path.GetFileName(data.FilePath));

            // 3. Run the command; any unexpected error ends here with a clear line (no TaskDialog in the cloud)
            CommandResult result;

            try
            {
                result = RunCommand(commandName, doc, jobParams);
            }
            catch (Exception ex)
            {
                // ToString() = type + message + where it happened (stack trace): the cloud "debugger"
                Log.Error(ex.ToString());
                result = CommandResult.Failure("Unexpected error: " + ex.Message);
            }

            if (result.Succeeded == true)
            {
                Log.Done(result.Message);
            }
            else
            {
                Log.Failed(result.Message);
            }

            return result.Succeeded;
        }

        // The "command" of params.json; without params.json, DeleteWalls (Activities created before v2)
        private static string GetCommandName(JobParams jobParams)
        {
            if (jobParams is null)
            {
                return DeleteWalls_Command.COMMAND_NAME;
            }
            else if (string.IsNullOrWhiteSpace(jobParams.Command) == true)
            {
                // Shown as "-" in the log; RunCommand turns it into a clear failure
                return "-";
            }
            else
            {
                return jobParams.Command.Trim();
            }
        }

        // Command names are compared ignoring upper/lower case ("exportifc" = "ExportIfc")
        private static bool IsCommand(string commandName, string expected)
        {
            return string.Equals(commandName, expected, StringComparison.OrdinalIgnoreCase);
        }

        // One branch per command: like adding a button to the Ribbon
        private static CommandResult RunCommand(string commandName, Document doc, JobParams jobParams)
        {
            if (commandName == "-")
            {
                return CommandResult.Failure(JobParams_Utilities.PARAMS_FILE_NAME + " has no \"command\"");
            }
            else if (IsCommand(commandName, DeleteWalls_Command.COMMAND_NAME) == true)
            {
                return DeleteWalls_Command.Execute(doc, jobParams);
            }
            else if (IsCommand(commandName, ExportIfc_Command.COMMAND_NAME) == true)
            {
                return ExportIfc_Command.Execute(doc, jobParams);
            }
            else
            {
                return CommandResult.Failure("Unknown command: " + commandName);
            }
        }
    }
}
