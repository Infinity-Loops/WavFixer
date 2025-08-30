using System;
using System.Collections.Generic;
using WavFixer.Interfaces;

namespace WavFixer.Commands
{
    public class HelpCommand : ICommand
    {
        private readonly Dictionary<string, ICommand> _commands;

        public string Name => "help";
        public string Description => "Show available commands";

        public HelpCommand(Dictionary<string, ICommand> commands)
        {
            _commands = commands;
        }

        public void Execute(string[] args)
        {
            Console.WriteLine("\nWAV Fixer - Available Commands:");
            Console.WriteLine("================================\n");

            foreach (var command in _commands.Values)
            {
                if (command.Name != "help")
                {
                    Console.WriteLine($"  {command.Name,-10} - {command.Description}");
                }
            }

            Console.WriteLine("\nUsage Examples:");
            Console.WriteLine("  WavFixer fix audio1.wav audio2.wav");
            Console.WriteLine("  WavFixer batch C:\\AudioFiles");
            Console.WriteLine("  WavFixer batch C:\\AudioFiles recursive");
            Console.WriteLine("\nDrag & Drop:");
            Console.WriteLine("  You can also drag WAV files directly onto WavFixer.exe");
        }
    }
}