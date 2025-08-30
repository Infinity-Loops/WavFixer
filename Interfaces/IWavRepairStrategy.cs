namespace WavFixer.Interfaces
{
    public interface IWavRepairStrategy
    {
        string Name { get; }
        int Priority { get; }
        bool CanRepair(string filePath);
        bool TryRepair(string inputPath, string outputPath);
    }
}