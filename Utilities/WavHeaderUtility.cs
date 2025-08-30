using System;
using System.IO;

namespace WavFixer.Utilities
{
    public static class WavHeaderUtility
    {
        public static int FindDataChunk(byte[] data)
        {
            for (int i = 0; i < data.Length - 4; i++)
            {
                if (data[i] == 'd' && data[i + 1] == 'a' && 
                    data[i + 2] == 't' && data[i + 3] == 'a')
                {
                    return i;
                }
            }
            return -1;
        }

        public static byte[] CreateWavHeader(byte[] audioData, int sampleRate = 44100, 
            short bitsPerSample = 16, short channels = 2)
        {
            using (var ms = new MemoryStream())
            using (var writer = new BinaryWriter(ms))
            {
                writer.Write("RIFF".ToCharArray());
                writer.Write((uint)(36 + audioData.Length));
                writer.Write("WAVE".ToCharArray());

                writer.Write("fmt ".ToCharArray());
                writer.Write(16);
                writer.Write((short)1);
                writer.Write(channels);
                writer.Write(sampleRate);
                writer.Write(sampleRate * channels * bitsPerSample / 8);
                writer.Write((short)(channels * bitsPerSample / 8));
                writer.Write(bitsPerSample);

                writer.Write("data".ToCharArray());
                writer.Write(audioData.Length);
                writer.Write(audioData);

                return ms.ToArray();
            }
        }

        public static byte[] RepairWavHeader(byte[] data, int dataChunkPos)
        {
            int audioDataStart = dataChunkPos + 8;
            int audioDataLength = data.Length - audioDataStart;
            
            if (audioDataLength <= 0)
                return CreateWavHeader(new byte[0]);

            byte[] audioData = new byte[audioDataLength];
            Array.Copy(data, audioDataStart, audioData, 0, audioDataLength);
            
            return CreateWavHeader(audioData);
        }
    }
}