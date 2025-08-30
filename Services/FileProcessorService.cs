using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WavFixer.Factories;
using WavFixer.Interfaces;
using WavFixer.Utilities;

namespace WavFixer.Services
{
    public class FileProcessorService : IFileProcessor
    {
        private readonly RepairStrategyFactory _strategyFactory;

        public FileProcessorService(RepairStrategyFactory strategyFactory)
        {
            _strategyFactory = strategyFactory;
        }

        public ProcessResult ProcessFile(string filePath)
        {
            var result = new ProcessResult
            {
                FilePath = filePath,
                Success = false
            };

            if (!File.Exists(filePath))
            {
                result.Message = "File not found";
                return result;
            }

            if (!FileUtility.IsWavFile(filePath))
            {
                result.Message = "Not a WAV file";
                return result;
            }

            try
            {
                string outputPath = FileUtility.GetOutputPath(filePath);
                var strategies = _strategyFactory.GetStrategies();

                foreach (var strategy in strategies)
                {
                    if (strategy.CanRepair(filePath))
                    {
                        if (strategy.TryRepair(filePath, outputPath))
                        {
                            result.Success = true;
                            result.OutputPath = outputPath;
                            result.RepairMethod = strategy.Name;
                            result.Message = "Successfully repaired";
                            return result;
                        }
                    }
                }

                result.Message = "Unable to repair file";
            }
            catch (Exception ex)
            {
                result.Message = $"Error: {ex.Message}";
            }

            return result;
        }

        public IEnumerable<ProcessResult> ProcessFiles(IEnumerable<string> filePaths)
        {
            return filePaths.Select(ProcessFile).ToList();
        }
    }
}