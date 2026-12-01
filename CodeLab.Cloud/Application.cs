using Autodesk.Revit.ApplicationServices;
using CodeLab.Cloud.General;
using DesignAutomationFramework;

namespace CodeLab.Cloud
{
    /// <summary>
    /// Entry point of the cloud add-in. Revit (inside Design Automation) calls OnStartup when it starts;
    /// the add-in subscribes to DesignAutomationReadyEvent, the "button click" of the cloud,
    /// raised when the input model is already opened.
    /// </summary>
    public class Application : IExternalDBApplication
    {
        /// <summary>Runs once when Revit starts: fills Globals and subscribes to the cloud event.</summary>
        public ExternalDBApplicationResult OnStartup(ControlledApplication ctlApp)
        {
            Globals.RegisterProperties(ctlApp);

            // += = "subscribe": when Design Automation is ready, call HandleDesignAutomationReady
            DesignAutomationBridge.DesignAutomationReadyEvent += HandleDesignAutomationReady;

            return ExternalDBApplicationResult.Succeeded;
        }

        /// <summary>Runs when Revit closes: cancels the subscription.</summary>
        public ExternalDBApplicationResult OnShutdown(ControlledApplication ctlApp)
        {
            DesignAutomationBridge.DesignAutomationReadyEvent -= HandleDesignAutomationReady;

            return ExternalDBApplicationResult.Succeeded;
        }

        // The event only hands the work to the router; e.Succeeded becomes the WorkItem status
        private static void HandleDesignAutomationReady(object sender, DesignAutomationReadyEventArgs e)
        {
            e.Succeeded = CommandRouter.Run(e.DesignAutomationData);
        }
    }
}
