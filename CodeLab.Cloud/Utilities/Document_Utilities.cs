using CodeLab.Cloud.General;

namespace CodeLab.Cloud.Utilities
{
    /// <summary>
    /// Document-level actions for the cloud: saving the result, and later opening/syncing ACC models.
    /// </summary>
    public static class Document_Utilities
    {
        /// <summary>
        /// Saves the document in the job folder with the given name (e.g. "result.rvt").
        /// The file name must match the output "localName" of the Activity, or Design Automation
        /// will not find the file to upload.
        /// </summary>
        /// <param name="doc">The document to save.</param>
        /// <param name="fileName">File name only, e.g. "result.rvt".</param>
        /// <returns>The full path of the saved file.</returns>
        public static string SaveAsInWorkingDirectory(Document doc, string fileName)
        {
            var fullPath = Path.Combine(Globals.WorkingDirectory, fileName);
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
