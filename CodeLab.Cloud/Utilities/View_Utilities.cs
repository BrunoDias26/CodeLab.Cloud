namespace CodeLab.Cloud.Utilities
{
    /// <summary>
    /// View helpers for the cloud. There is no active view in Design Automation:
    /// views are found by name (e.g. the 3D view that defines what goes into an export).
    /// </summary>
    public static class View_Utilities
    {
        /// <summary>
        /// Finds a 3D view (not a template) by its exact name.
        /// </summary>
        /// <param name="doc">The Revit document.</param>
        /// <param name="viewName">The view name as shown in the Project Browser, e.g. "IFC Export".</param>
        /// <returns>The 3D view, or null when there is no 3D view with that name.</returns>
        public static View3D Get3DViewByName(Document doc, string viewName)
        {
            if (doc is null || string.IsNullOrWhiteSpace(viewName) == true)
            {
                return null;
            }

            var views = new FilteredElementCollector(doc)
                .OfClass(typeof(View3D))
                .Cast<View3D>();

            foreach (var view in views)
            {
                // View templates are also View3D: skip them
                if (view.IsTemplate == false && view.Name == viewName)
                {
                    return view;
                }
            }

            return null;
        }
    }
}
