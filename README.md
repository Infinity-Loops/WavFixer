# WavFixer

A command-line tool for repairing corrupted WAV audio files. If you've ever had a recording app crash mid-session or recovered audio files from a damaged drive, you know how frustrating corrupted headers can be. This tool attempts to fix those files.

## What it does

WavFixer tries multiple approaches to salvage your audio data when the WAV header is corrupted or missing entirely. It won't perform miracles - if the actual audio data is corrupted, there's not much anyone can do - but it handles header issues pretty well.

## Installation

Build from source with .NET 8:
```bash
git clone https://github.com/yourusername/WavFixer.git
cd WavFixer
dotnet build
```

## How to use it

### The easy way (drag and drop)

Just drag your broken WAV files onto `WavFixer.exe`. It'll process them and save fixed versions with `_fixed` added to the filename.

### Command line

If you prefer the terminal or need to process multiple files:

```bash
# Fix specific files
WavFixer fix broken.wav another.wav

# Process all WAV files in a folder
WavFixer batch C:\MyAudio

# Include subfolders too
WavFixer batch C:\MyAudio recursive

# Show help
WavFixer help
```

Fixed files are saved in the same directory as the originals with `_fixed` in the name. If a file with that name already exists, it'll add numbers (_fixed_1, _fixed_2, etc).

## How it works

The tool uses two different repair strategies, trying them in order until one works:

### 1. Raw Data Repair
First, it examines the raw bytes of your file. If the RIFF header is missing or corrupted, it tries to:
- Locate any existing data chunks in the file
- Reconstruct a proper WAV header based on what it finds
- Fix incorrect file size values that often cause players to fail

If it can't find any recognizable WAV structure, it assumes the file contains raw PCM audio data and wraps it with a standard 44.1kHz, 16-bit stereo header. Not always perfect, but often good enough.

### 2. NAudio Recovery
If the raw approach doesn't work, it hands the file over to NAudio's more sophisticated parsers. NAudio is pretty forgiving with malformed files and can often extract audio even when the header is partially corrupted. As a last resort, it treats the entire file as raw PCM data.

## When it won't work

- The actual audio data is corrupted (you'll get noise or silence)
- The file isn't actually audio data
- The audio is in a format that just happens to have a .wav extension but isn't PCM

## Project structure

The code is organized to be easily extended if you want to add your own repair strategies:

```
WavFixer/
├── Interfaces/       # Contracts for strategies and commands
├── Strategies/       # Different repair approaches
├── Commands/         # CLI command implementations
├── Services/         # Core processing logic
├── Handlers/         # Command routing
├── Factories/        # Strategy creation
└── Utilities/        # Helper functions
```

## Adding your own repair strategy

Create a class implementing `IWavRepairStrategy`:

```csharp
public class MyCustomStrategy : IWavRepairStrategy
{
    public string Name => "My Custom Fix";
    public int Priority => 3;  // Higher numbers run later
    
    public bool CanRepair(string filePath) 
    {
        // Check if your strategy applies
    }
    
    public bool TryRepair(string inputPath, string outputPath)
    {
        // Your repair logic here
    }
}
```

Then register it in `RepairStrategyFactory`.

## Requirements

- .NET 8.0 Runtime
- Windows (tested), should work on Linux/Mac with .NET

## License

Do whatever you want with it. If it saves your files, great. If not, sorry.

## Troubleshooting

**"File too small to be a valid WAV file"**  
The file has less than 44 bytes, which is the minimum for a WAV header. Probably not recoverable.

**"[FAIL] filename.wav: Not a WAV file"**  
Make sure the file actually has a .wav extension. The tool filters by extension to avoid processing random files.

**Output sounds wrong (wrong speed, pitch, etc)**  
The tool had to guess the audio format. Try opening the fixed file in an audio editor like Audacity and changing the sample rate or bit depth.

## Contributing

Found a WAV file it can't fix? Open an issue with details about how the file got corrupted. Pull requests for new repair strategies are welcome.