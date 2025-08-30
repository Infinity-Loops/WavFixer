namespace WavFixer.Interfaces
{
    public interface IFileProcessor
    {
        ProcessResult ProcessFile(string filePath);
        IEnumerable<ProcessResult> ProcessFiles(IEnumerable<string> filePaths);
    }

    public class ProcessResult
    {
        public string FilePath { get; set; } = string.Empty;
        public string? OutputPath { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? RepairMethod { get; set; }
    }
}