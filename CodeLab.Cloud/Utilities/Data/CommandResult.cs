namespace CodeLab.Cloud.Utilities
{
    /// <summary>
    /// The answer of a command to the router: did it work, and what to write in the report.
    /// Cloud version of the CodeLab Result/FormResult: the router turns it into e.Succeeded.
    /// </summary>
    public class CommandResult
    {
        /// <summary>True when the command did its job; becomes e.Succeeded (WorkItem "success").</summary>
        public bool Succeeded { get; set; }

        /// <summary>Summary written in the last log line (DONE or FAIL).</summary>
        public string Message { get; set; } = "";

        /// <summary>Creates a successful result.</summary>
        /// <param name="message">Summary for the DONE line, e.g. "12 walls deleted".</param>
        public static CommandResult Success(string message)
        {
            return new CommandResult { Succeeded = true, Message = message };
        }

        /// <summary>Creates a failed result.</summary>
        /// <param name="message">Reason for the FAIL line, e.g. "No walls found".</param>
        public static CommandResult Failure(string message)
        {
            return new CommandResult { Succeeded = false, Message = message };
        }
    }
}
