using CodeLab.Cloud.Commands;
using CodeLab.Cloud.Utilities;
using DesignAutomationFramework;

namespace CodeLab.Cloud.General
{
    /// <summary>
    /// Decides which commands run and wraps them with the first/last log lines and error handling.
    /// Cloud version of the CodeLab Ribbon + Availability: there is no button, so the router "clicks" for the user.
    /// The commands come from "commands" (or the old "command") of params.json; without params.json
    /// (Activities created before v2, e.g. DeleteWalls2024), it runs DeleteWalls.
    /// Every output goes to Globals.ResultsDirectory, which the Activity uploads as ONE zip.
    /// </summary>
    public static class CommandRouter
    {
        /// <summary>
        /// Creates the results folder, reads params.json, checks the input, runs the commands in order
        /// and writes the START and DONE/FAIL lines (one per command, plus a summary when there are several).
        /// </summary>
        /// <param name="data">What Design Automation gives the add-in: the opened model, its path, the Revit app.</param>
        /// <returns>True when ALL commands succeeded (becomes e.Succeeded, the WorkItem "success").</returns>
        public static bool Run(DesignAutomationData data)
        {
            // 0. Output folder first: from here on every log line is also written in results\log.txt
            Directory.CreateDirectory(Globals.ResultsDirectory);

            // 1. The job answers (params.json) say which commands run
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

            var commandNames = GetCommandNames(jobParams);

            if (paramsError != "")
            {
                // Unreadable params.json: the commands are unknown, not the DeleteWalls default
                commandNames = new List<string> { "-" };
            }

            // Label of the job lines, e.g. "PrintSheets+ExportIfc"
            var jobLabel = string.Join("+", commandNames);

            Log.Start(jobLabel, "Revit " + Globals.RevitVersion + " | " + Globals.AddinName + " " + Globals.AddinVersionNumber);

            if (paramsError != "")
            {
                Log.Failed("Invalid " + JobParams_Utilities.PARAMS_FILE_NAME + ": " + paramsError);
                return false;
            }

            if (jobParams is null)
            {
                Log.Warning("No " + JobParams_Utilities.PARAMS_FILE_NAME + ": running " + jobLabel + " (Activity without a params input)");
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

            if (commandNames.Count > 1)
            {
                Log.Info("Commands (in this order): " + string.Join(", ", commandNames));
            }

            // 3. Run the commands one after the other: a failure does not stop the next ones,
            //    but the job ends as failed (the log shows which one)
            var failedCount = 0;

            foreach (var commandName in commandNames)
            {
                Log.SetCommand(commandName);

                bool succeeded = RunOneCommand(commandName, doc, jobParams);

                if (succeeded == false)
                {
                    failedCount = failedCount + 1;
                }
            }

            // 4. Summary line, only when there are several commands (one command already has its DONE/FAIL)
            if (commandNames.Count > 1)
            {
                Log.SetCommand(jobLabel);

                if (failedCount == 0)
                {
                    Log.Done("All " + commandNames.Count + " commands succeeded");
                }
                else
                {
                    Log.Failed(failedCount + " of " + commandNames.Count + " commands failed");
                }
            }

            return failedCount == 0;
        }

        // Runs one command; any unexpected error ends here with a clear line (no TaskDialog in the cloud)
        private static bool RunOneCommand(string commandName, Document doc, JobParams jobParams)
        {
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

        // The "commands" of params.json, or the old single "command";
        // without params.json, DeleteWalls (Activities created before v2)
        private static List<string> GetCommandNames(JobParams jobParams)
        {
            var names = new List<string>();

            if (jobParams is null)
            {
                names.Add(DeleteWalls_Command.COMMAND_NAME);
                return names;
            }

            foreach (var name in jobParams.Commands)
            {
                if (string.IsNullOrWhiteSpace(name) == false)
                {
                    names.Add(name.Trim());
                }
            }

            if (names.Count == 0 && string.IsNullOrWhiteSpace(jobParams.Command) == false)
            {
                names.Add(jobParams.Command.Trim());
            }

            if (names.Count == 0)
            {
                // Shown as "-" in the log; RunCommand turns it into a clear failure
                names.Add("-");
            }

            return names;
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
                return CommandResult.Failure(JobParams_Utilities.PARAMS_FILE_NAME + " has no \"commands\" (or \"command\")");
            }
            else if (IsCommand(commandName, DeleteWalls_Command.COMMAND_NAME) == true)
            {
                return DeleteWalls_Command.Execute(doc, jobParams);
            }
            else if (IsCommand(commandName, ExportIfc_Command.COMMAND_NAME) == true)
            {
                return ExportIfc_Command.Execute(doc, jobParams);
            }
            else if (IsCommand(commandName, PrintSheets_Command.COMMAND_NAME) == true)
            {
                return PrintSheets_Command.Execute(doc, jobParams);
            }
            else if (IsCommand(commandName, ExportSchedules_Command.COMMAND_NAME) == true)
            {
                return ExportSchedules_Command.Execute(doc, jobParams);
            }
            else
            {
                return CommandResult.Failure("Unknown command: " + commandName);
            }
        }
    }
}
