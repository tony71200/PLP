using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using StitchingImage.NeighborHarness.Contracts;

namespace StitchingImage.NeighborHarness.Serialization
{
    public static class JsonFile
    {
        public static AlignmentCase ReadCase(string path)
        {
            return Read<AlignmentCase>(path);
        }

        public static NativeRunResult ReadResult(string path)
        {
            return Read<NativeRunResult>(path);
        }

        public static void WriteResult(string path, NativeRunResult result)
        {
            Write(path, result);
        }

        private static T Read<T>(string path)
        {
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                var serializer = new DataContractJsonSerializer(typeof(T));
                return (T)serializer.ReadObject(stream);
            }
        }

        private static void Write<T>(string path, T value)
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var serializer = new DataContractJsonSerializer(typeof(T));
            using (var stream = new MemoryStream())
            {
                serializer.WriteObject(stream, value);
                var json = Encoding.UTF8.GetString(stream.ToArray());
                File.WriteAllText(path, json, new UTF8Encoding(false));
            }
        }
    }
}
