using System;
using System.IO;

namespace WavFixer.Utilities
{
    public static class FileUtility
    {
        public static string GetOutputPath(string inputPath, string suffix = "_fixed")
        {
            string directory = Path.GetDirectoryName(inputPath) ?? "";
            string fileName = Path.GetFileNameWithoutExtension(inputPath);
            string extension = Path.GetExtension(inputPath);
            
            string outputPath = Path.Combine(directory, $"{fileName}{suffix}{extension}");
            
            int counter = 1;
            while (File.Exists(outputPath))
            {
                outputPath = Path.Combine(directory, $"{fileName}{suffix}_{counter}{extension}");
                counter++;
            }
            
            return outputPath;
        }

        public static bool IsWavFile(string filePath)
        {
            return Path.GetExtension(filePath).Equals(".wav", StringComparison.OrdinalIgnoreCase);
        }
    }
}