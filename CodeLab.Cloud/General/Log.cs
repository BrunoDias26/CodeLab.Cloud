using System.Diagnostics;
using System.Globalization;

namespace CodeLab.Cloud.General
{
    /// <summary>
    /// Writes readable lines to the WorkItem report (report.txt) AND to results\log.txt.
    /// In Design Automation everything written with Console.WriteLine goes to the report,
    /// so this is our "message box": the only way to talk to whoever reads the result.
    /// The copy in log.txt travels inside the result zip (and keeps the zip from ever being empty).
    /// Line format: [CodeLab.Cloud] +12.3s | INFO  | DeleteWalls | 12 walls found
    /// </summary>
    public static class Log
    {
        /// <summary>Prefix that makes our lines easy to find among Autodesk's lines.</summary>
        public const string PREFIX = "[CodeLab.Cloud]";

        /// <summary>File name of the log copy inside the results folder.</summary>
        public const string LOG_FILE_NAME = "log.txt";

        // Time since Start: shows which step is slow (in Design Automation, time = cost)
        private static readonly Stopwatch _stopwatch = new Stopwatch();

        // Command being logged; "-" until Start is called
        private static string _commandName = "-";

        /// <summary>
        /// First line of a command: restarts the clock and remembers the command name.
        /// </summary>
        /// <param name="commandName">Name shown in every line, e.g. "DeleteWalls".</param>
        /// <param name="message">Text of the START line.</param>
        public static void Start(string commandName, string message)
        {
            _commandName = commandName;
            _stopwatch.Restart();
            Write("START", message);
        }

        /// <summary>
        /// Changes the command shown in the next lines WITHOUT restarting the clock
        /// (several commands in one job: the time keeps counting from the job start).
        /// </summary>
        /// <param name="commandName">Name shown in every line, e.g. "PrintSheets".</param>
        public static void SetCommand(string commandName)
        {
            _commandName = commandName;
        }

        /// <summary>Normal progress message.</summary>
        public static void Info(string message)
        {
            Write("INFO", message);
        }

        /// <summary>Something unexpected that did not stop the command.</summary>
        public static void Warning(string message)
        {
            Write("WARN", message);
        }

        /// <summary>Something that went wrong.</summary>
        public static void Error(string message)
        {
            Write("ERROR", message);
        }

        /// <summary>Last line when the command succeeded.</summary>
        public static void Done(string message)
        {
            Write("DONE", message);
        }

        /// <summary>Last line when the command failed.</summary>
        public static void Failed(string message)
        {
            Write("FAIL", message);
        }

        private static void Write(string level, string message)
        {
            // InvariantCulture: always "12.3" (with a dot), whatever the machine language
            var seconds = _stopwatch.Elapsed.TotalSeconds.ToString("0.0", CultureInfo.InvariantCulture);

            // PadRight keeps the columns aligned: "INFO " and "START" have the same width
            var line = PREFIX + " +" + seconds + "s | " + level.PadRight(5) + " | " + _commandName + " | " + message;

            Console.WriteLine(line);

            // Copy in results\log.txt: only when the router already created the folder
            if (Directory.Exists(Globals.ResultsDirectory) == true)
            {
                var logPath = Path.Combine(Globals.ResultsDirectory, LOG_FILE_NAME);
                File.AppendAllText(logPath, line + Environment.NewLine);
            }
        }
    }
}
