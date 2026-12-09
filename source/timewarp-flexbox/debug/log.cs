#region Purpose
// Custom log handler invoked for Yoga log messages.
#endregion

#region Design
// - Ports the logging in yoga/debug/Log.cpp (non-Android branch). DefaultLog writes Error and Fatal to stderr and everything else to stdout.
// - Console is the default logger sink; the library takes no dependency on TimeWarp.Terminal, hence the RS0030 suppression.
// - VLog is the anonymous vlog helper: it uses DefaultLog when no config is given.
#endregion

namespace TimeWarp.Flexbox;

public delegate void YogaLogHandler(object? context, LogLevel logLevel, string message);

internal static class YogaLog
{
  public static void Log(LogLevel logLevel, string message) =>
    VLog(null, null, logLevel, message);

  public static void Log(Node? node, LogLevel logLevel, string message) =>
    VLog(node?.Config, node, logLevel, message);

  public static void Log(Config? config, LogLevel logLevel, string message) =>
    VLog(config, null, logLevel, message);

#pragma warning disable RS0030
  public static void DefaultLog(object? context, LogLevel logLevel, string message)
  {
    _ = context;
    switch (logLevel)
    {
      case LogLevel.Error:
      case LogLevel.Fatal:
        Console.Error.WriteLine(message);
        break;
      case LogLevel.Warn:
      case LogLevel.Info:
      case LogLevel.Debug:
      case LogLevel.Verbose:
      default:
        Console.WriteLine(message);
        break;
    }
  }
#pragma warning restore RS0030

  private static void VLog(Config? config, Node? node, LogLevel logLevel, string message)
  {
    if (config is null)
    {
      DefaultLog(node, logLevel, message);
    }
    else
    {
      config.Log(node, logLevel, message);
    }
  }
}
