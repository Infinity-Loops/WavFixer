using System;
using System.Reflection;
using WavFixer.Commands;
using WavFixer.Factories;
using WavFixer.Handlers;
using WavFixer.Services;

namespace WavFixer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var strategyFactory = new RepairStrategyFactory();
            var fileProcessor = new FileProcessorService(strategyFactory);
            var commandHandler = new CommandHandler();

            var fixCommand = new FixCommand(fileProcessor);
            var batchCommand = new BatchCommand(fileProcessor);
            
            commandHandler.RegisterCommand(fixCommand);
            commandHandler.RegisterCommand(batchCommand);
            
            var commands = new System.Collections.Generic.Dictionary<string, Interfaces.ICommand>
            {
                { fixCommand.Name, fixCommand },
                { batchCommand.Name, batchCommand }
            };
            
            var helpCommand = new HelpCommand(commands);
            commandHandler.RegisterCommand(helpCommand);
            commands[helpCommand.Name] = helpCommand;

            var version = Assembly.GetExecutingAssembly().GetName().Version;
            Console.WriteLine($"WAV File Fixer v{version?.Major}.{version?.Minor}.{version?.Build}");
            Console.WriteLine("===================\n");

            if (args.Length == 0)
            {
                helpCommand.Execute(new string[0]);
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
                return;
            }

            commandHandler.HandleInput(args);

            if (ShouldWaitForKeyPress(args))
            {
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }
        }

        private static bool ShouldWaitForKeyPress(string[] args)
        {
            if (args.Length == 0) return true;
            
            var firstArg = args[0].ToLower();
            return firstArg.EndsWith(".wav") || 
                   firstArg.Contains("\\") || 
                   firstArg.Contains("/");
        }
    }
}
