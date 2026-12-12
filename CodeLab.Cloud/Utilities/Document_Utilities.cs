using CodeLab.Cloud.General;

namespace CodeLab.Cloud.Utilities
{
    /// <summary>
    /// Document-level actions for the cloud: saving the result, and later opening/syncing ACC models.
    /// </summary>
    public static class Document_Utilities
    {
        /// <summary>
        /// Saves the document in the results folder (Globals.ResultsDirectory) with the given name,
        /// e.g. "model.rvt": it goes to the result zip with the other outputs.
        /// From here on the opened document IS this file (Revit "Save As" rule).
        /// </summary>
        /// <param name="doc">The document to save.</param>
        /// <param name="fileName">File name only, e.g. "model.rvt".</param>
        /// <returns>The full path of the saved file.</returns>
        public static string SaveAsInResultsDirectory(Document doc, string fileName)
        {
            var fullPath = Path.Combine(Globals.ResultsDirectory, fileName);
            var modelPath = ModelPathUtils.ConvertUserVisiblePathToModelPath(fullPath);

            var options = new SaveAsOptions();
            options.OverwriteExistingFile = true;

            // A workshared model can only be "saved as" as a new central file
            if (doc.IsWorkshared == true)
            {
                var worksharingOptions = new WorksharingSaveAsOptions();
                worksharingOptions.SaveAsCentral = true;
                options.SetWorksharingOptions(worksharingOptions);
            }

            doc.SaveAs(modelPath, options);

            return fullPath;
        }
    }
}
