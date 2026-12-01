using CodeLab.Cloud.General;
using CodeLab.Cloud.Utilities;

namespace CodeLab.Cloud.Commands
{
    /// <summary>
    /// Deletes all walls of the input model and saves it as result.rvt.
    /// Cloud port of the APS tutorial sample (DeleteWalls): the first command of CodeLab.Cloud.
    /// Activity: input "rvtFile" (localName input.rvt) → output "result" (localName result.rvt).
    /// </summary>
    public static class DeleteWalls_Command
    {
        /// <summary>Name used by the router and shown in the log.</summary>
        public const string COMMAND_NAME = "DeleteWalls";

        /// <summary>Output file: must match the "localName" of the Activity output.</summary>
        public const string RESULT_FILE_NAME = "result.rvt";

        /// <summary>
        /// Runs the command on the input model.
        /// </summary>
        /// <param name="doc">The input model, already opened by Design Automation.</param>
        /// <param name="jobParams">The params.json answers. Not used yet (DeleteWalls has no options);
        /// every command has the same "door" (doc, jobParams) so the router calls them all the same way.</param>
        /// <returns>Success with the number of deleted walls, or failure with the reason.</returns>
        public static CommandResult Execute(Document doc, JobParams jobParams)
        {
            // 1. Collect
            var walls = Element_Utilities.GetElementsOfCategory(doc, BuiltInCategory.OST_Walls);
            Log.Info(walls.Count + " walls found");

            if (walls.Count == 0)
            {
                // Not an error: the result is the same model, but the output file must still exist
                Log.Warning("No walls to delete: saving the model unchanged");
            }
            else
            {
                // 2. Delete inside a transaction
                var wallIds = walls.Select(wall => wall.Id).ToList();

                using (var t = new Transaction(doc, "CodeLab.Cloud: Delete walls"))
                {
                    t.Start();

                    // Delete returns everything removed: the walls AND what they host (doors, windows)
                    var deletedIds = doc.Delete(wallIds);

                    if (t.Commit() != TransactionStatus.Committed)
                    {
                        return CommandResult.Failure("The transaction was not committed");
                    }

                    Log.Info(deletedIds.Count + " elements deleted (walls + hosted elements)");
                }
            }

            // 3. Save the output where Design Automation will pick it up
            Document_Utilities.SaveAsInWorkingDirectory(doc, RESULT_FILE_NAME);
            Log.Info(RESULT_FILE_NAME + " saved");

            // 4. Inform
            return CommandResult.Success(walls.Count + " walls deleted");
        }
    }
}
