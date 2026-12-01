using System.Runtime.Serialization.Json;
using System.Text;

namespace CodeLab.Cloud.Utilities
{
    /// <summary>
    /// Reads and writes JSON with DataContractJsonSerializer: it comes with .NET itself (Framework 4.8 and .NET 8),
    /// so there is no extra package to ship in the AppBundle zip.
    /// The classes use [DataContract] / [DataMember] to say which property matches which JSON field.
    /// </summary>
    public static class Json_Utilities
    {
        /// <summary>
        /// Reads a JSON file into an object.
        /// The file can be UTF-8 or UTF-16 (Design Automation saves inline params as 'Unicode' = UTF-16 with BOM):
        /// ReadAllText detects the encoding by the BOM, so the JSON reader always gets plain UTF-8.
        /// Note: the "= ..." initializers of the class are skipped; fields missing in the JSON come as null.
        /// </summary>
        /// <typeparam name="T">A [DataContract] class.</typeparam>
        /// <param name="path">Full path of the JSON file.</param>
        /// <returns>The object, or null when the file has "null".</returns>
        /// <exception cref="System.Runtime.Serialization.SerializationException">The file is not valid JSON.</exception>
        public static T ReadFile<T>(string path) where T : class
        {
            var json = File.ReadAllText(path);
            var bytes = Encoding.UTF8.GetBytes(json);
            var serializer = new DataContractJsonSerializer(typeof(T));

            using (var stream = new MemoryStream(bytes))
            {
                return serializer.ReadObject(stream) as T;
            }
        }

        /// <summary>
        /// Writes an object as JSON text, e.g. a block of the IFC setup that the exporter wants as text.
        /// </summary>
        /// <typeparam name="T">A [DataContract] class.</typeparam>
        /// <param name="value">The object to write.</param>
        /// <returns>The JSON text.</returns>
        public static string ToJson<T>(T value) where T : class
        {
            var serializer = new DataContractJsonSerializer(typeof(T));

            using (var stream = new MemoryStream())
            {
                serializer.WriteObject(stream, value);
                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }
    }
}
