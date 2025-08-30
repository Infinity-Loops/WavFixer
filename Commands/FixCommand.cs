using System;
using System.Linq;
using WavFixer.Interfaces;
using WavFixer.Services;

namespace WavFixer.Commands
{
    public class FixCommand : ICommand
    {
        private readonly IFileProcessor _fileProcessor;

        public string Name => "fix";
        public string Description => "Fix corrupted WAV file headers";

        public FixCommand(IFileProcessor fileProcessor)
        {
            _fileProcessor = fileProcessor;
        }

        public void Execute(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("No files specified. Use: fix <file1> <file2> ...");
                return;
            }

            var results = _fileProcessor.ProcessFiles(args);

            foreach (var result in results)
            {
                if (result.Success)
                {
                    Console.WriteLine($"[OK] {result.FilePath} -> {result.OutputPath} [{result.RepairMethod}]");
                }
                else
                {
                    Console.WriteLine($"[FAIL] {result.FilePath}: {result.Message}");
                }
            }

            var successCount = results.Count(r => r.Success);
            var totalCount = results.Count();
            Console.WriteLine($"\nProcessed {successCount}/{totalCount} files successfully");
        }
    }
}