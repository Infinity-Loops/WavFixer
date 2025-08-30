using System;
using System.IO;
using NAudio.Wave;
using WavFixer.Interfaces;
using WavFixer.Utilities;

namespace WavFixer.Strategies
{
    public class RawDataRepairStrategy : IWavRepairStrategy
    {
        public string Name => "Raw Data Repair";
        public int Priority => 1;

        public bool CanRepair(string filePath)
        {
            try
            {
                var fileData = File.ReadAllBytes(filePath);
                return fileData.Length >= 44;
            }
            catch
            {
                return false;
            }
        }

        public bool TryRepair(string inputPath, string outputPath)
        {
            try
            {
                var fileData = File.ReadAllBytes(inputPath);
                
                if (fileData.Length < 44)
                    return false;

                bool hasRiffHeader = fileData[0] == 'R' && fileData[1] == 'I' && 
                                    fileData[2] == 'F' && fileData[3] == 'F';

                if (!hasRiffHeader)
                {
                    int dataChunkPos = WavHeaderUtility.FindDataChunk(fileData);
                    fileData = dataChunkPos == -1 
                        ? WavHeaderUtility.CreateWavHeader(fileData) 
                        : WavHeaderUtility.RepairWavHeader(fileData, dataChunkPos);
                }
                else
                {
                    uint fileSize = (uint)(fileData.Length - 8);
                    byte[] sizeBytes = BitConverter.GetBytes(fileSize);
                    Array.Copy(sizeBytes, 0, fileData, 4, 4);

                    int dataPos = WavHeaderUtility.FindDataChunk(fileData);
                    if (dataPos > 0)
                    {
                        uint dataSize = (uint)(fileData.Length - dataPos - 8);
                        byte[] dataSizeBytes = BitConverter.GetBytes(dataSize);
                        Array.Copy(dataSizeBytes, 0, fileData, dataPos + 4, 4);
                    }
                }

                File.WriteAllBytes(outputPath, fileData);
                return ValidateWavFile(outputPath);
            }
            catch
            {
                return false;
            }
        }

        private bool ValidateWavFile(string filePath)
        {
            try
            {
                using (var reader = new WaveFileReader(filePath))
                {
                    return reader.Length > 0;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}