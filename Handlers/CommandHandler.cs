using System;
using System.Collections.Generic;
using System.Linq;
using WavFixer.Interfaces;

namespace WavFixer.Handlers
{
    public class CommandHandler : ICommandHandler
    {
        private readonly Dictionary<string, ICommand> _commands;

        public CommandHandler()
        {
            _commands = new Dictionary<string, ICommand>(StringComparer.OrdinalIgnoreCase);
        }

        public void RegisterCommand(ICommand command)
        {
            _commands[command.Name] = command;
        }

        public void HandleInput(string[] args)
        {
            if (args == null || args.Length == 0)
            {
                ShowUsage();
                return;
            }

            string commandName = args[0];
            
            if (IsFilePath(commandName))
            {
                if (_commands.TryGetValue("fix", out var fixCommand))
                {
                    fixCommand.Execute(args);
                }
                else
                {
                    Console.WriteLine("Fix command not registered");
                }
                return;
            }

            if (_commands.TryGetValue(commandName, out var command))
            {
                var commandArgs = args.Skip(1).ToArray();
                command.Execute(commandArgs);
            }
            else
            {
                Console.WriteLine($"Unknown command: {commandName}");
                ShowUsage();
            }
        }

        private bool IsFilePath(string arg)
        {
            return arg.Contains("\\") || arg.Contains("/") || arg.EndsWith(".wav", StringComparison.OrdinalIgnoreCase);
        }

        private void ShowUsage()
        {
            Console.WriteLine("\nUsage: WavFixer <command> [arguments]");
            Console.WriteLine("       WavFixer <wav files...>");
            Console.WriteLine("\nType 'WavFixer help' for available commands");
        }
    }
}