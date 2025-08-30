using System;
using System.IO;
using System.Linq;
using WavFixer.Interfaces;
using WavFixer.Services;

namespace WavFixer.Commands
{
    public class BatchCommand : ICommand
    {
        private readonly IFileProcessor _fileProcessor;

        public string Name => "batch";
        public string Description => "Process all WAV files in a directory";

        public BatchCommand(IFileProcessor fileProcessor)
        {
            _fileProcessor = fileProcessor;
        }

        public void Execute(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("No directory specified. Use: batch <directory> [recursive]");
                return;
            }

            string directory = args[0];
            bool recursive = args.Length > 1 && args[1].Equals("recursive", StringComparison.OrdinalIgnoreCase);

            if (!Directory.Exists(directory))
            {
                Console.WriteLine($"Directory not found: {directory}");
                return;
            }

            var searchOption = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            var wavFiles = Directory.GetFiles(directory, "*.wav", searchOption);

            if (wavFiles.Length == 0)
            {
                Console.WriteLine($"No WAV files found in {directory}");
                return;
            }

            Console.WriteLine($"Found {wavFiles.Length} WAV files. Processing...\n");

            var results = _fileProcessor.ProcessFiles(wavFiles);

            foreach (var result in results)
            {
                if (result.Success)
                {
                    Console.WriteLine($"[OK] {Path.GetFileName(result.FilePath)} [{result.RepairMethod}]");
                }
                else
                {
                    Console.WriteLine($"[FAIL] {Path.GetFileName(result.FilePath)}: {result.Message}");
                }
            }

            var successCount = results.Count(r => r.Success);
            Console.WriteLine($"\nBatch processing complete: {successCount}/{wavFiles.Length} files fixed");
        }
    }
}