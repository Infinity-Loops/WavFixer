using System;
using System.IO;
using NAudio.Wave;
using WavFixer.Interfaces;

namespace WavFixer.Strategies
{
    public class NAudioRepairStrategy : IWavRepairStrategy
    {
        public string Name => "NAudio Repair";
        public int Priority => 2;

        public bool CanRepair(string filePath)
        {
            return File.Exists(filePath);
        }

        public bool TryRepair(string inputPath, string outputPath)
        {
            try
            {
                using (var reader = new AudioFileReader(inputPath))
                {
                    WaveFileWriter.CreateWaveFile(outputPath, reader);
                    return true;
                }
            }
            catch
            {
                return TryRawPcmApproach(inputPath, outputPath);
            }
        }

        private bool TryRawPcmApproach(string inputPath, string outputPath)
        {
            try
            {
                using (var raw = new RawSourceWaveStream(
                    File.OpenRead(inputPath), 
                    new WaveFormat(44100, 16, 2)))
                {
                    WaveFileWriter.CreateWaveFile(outputPath, raw);
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}