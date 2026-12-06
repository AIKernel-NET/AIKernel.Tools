namespace AIKernel.CLI.Commands;

/// <summary>[EN] Documents this public package API member. [JA] HelpCommand を表します。</summary>
/// <include file="docs.en.xml" path="doc/members/member[@name='T:AIKernel.CLI.Commands.HelpCommand']" />
/// <include file="docs.ja.xml" path="doc/members/member[@name='T:AIKernel.CLI.Commands.HelpCommand']" />
public static class HelpCommand
{
    /// <summary>[EN] Documents this public package API member. [JA] Run を実行します。</summary>
    /// <include file="docs.en.xml" path="doc/members/member[@name='M:AIKernel.CLI.Commands.HelpCommand.Run']" />
    /// <include file="docs.ja.xml" path="doc/members/member[@name='M:AIKernel.CLI.Commands.HelpCommand.Run']" />
    public static int Run(string[] args)
    {
        Show();
        return 0;
    }

    /// <summary>[EN] Documents this public package API member. [JA] Show を実行します。</summary>
    /// <include file="docs.en.xml" path="doc/members/member[@name='M:AIKernel.CLI.Commands.HelpCommand.Show']" />
    /// <include file="docs.ja.xml" path="doc/members/member[@name='M:AIKernel.CLI.Commands.HelpCommand.Show']" />
    public static void Show()
    {
        Console.WriteLine("""
AIKernel CLI (aik)
Usage:
  aik <command> [options]

Commands:
  help        Show this help
  version     Show version
  vfs         Inspect Virtual File System
  rom         Inspect or build ROM artifacts
  nomos       Alias for ROM / Canon inspection
  clock       Inspect KernelClock
  chronos     Alias for timeline inspection
  replay      Alias for timeline inspection
  runtime     Invoke standard runtime capabilities
  monolith    Edit the local Monolith configuration
  system      Inspect standard provider system metadata
  capabilities
              List or invoke standard capability modules
  exec        Execute a local DSL pipeline
  skills      List, show, or invoke SKILL.md capabilities
  install     Install dynamic providers into a local provider directory
  providers   Load provider manifests, list capabilities, and invoke modules
  gpu         List and run OS compute providers
  run         Start a logical OS process
  ps          List logical OS processes
  kill        Stop a logical OS process
  restart     Restart a logical OS process
  logs        Show logical OS logs
  schedule    Manage scheduled OS commands

Examples:
  aik vfs tree
  aik rom view
  aik nomos view
  aik clock now
  aik runtime ping
  aik chronos timeline
  aik replay timeline
  aik system info
  aik capabilities list
  aik exec run pipeline.json input.text=hello
  aik skills list --root ./skills
  aik repo add <id> <https-catalog-url>
  aik install [source/]<package>:<version|last>
  aik packages | mounts | mount <installation-id> </path> | unmount <mount-id>
  aik install provider dynamic-pipeline
  aik providers list --dir ./providers
  aik providers capabilities --dir ./providers
  aik providers invoke openai.chat chat.completion --dir ./providers prompt=hello
  aik gpu list
  aik gpu verify
  aik gpu pending
  aik gpu verify-native --provider dawn --package provider.nupkg
  aik gpu verify-native --provider cuda-driver --package AIKernel.Kernel.nupkg
  aik gpu verify-native --provider cuda-driver --library native-library
  aik gpu run vector-add --a a.bin --b b.bin
  aik run sample
  aik ps
  aik logs sample
  aik schedule add --every 1m "aik system info"
""");
    }

    /// <summary>[EN] Documents this public package API member. [JA] Unknown を実行します。</summary>
    /// <include file="docs.en.xml" path="doc/members/member[@name='M:AIKernel.CLI.Commands.HelpCommand.Unknown']" />
    /// <include file="docs.ja.xml" path="doc/members/member[@name='M:AIKernel.CLI.Commands.HelpCommand.Unknown']" />
    public static int Unknown(string cmd)
    {
        Console.WriteLine($"Unknown command: {cmd}");
        Console.WriteLine("Use 'aik help' to see available commands.");
        return 1;
    }
}
