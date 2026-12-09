#region Purpose
// Exception thrown when a fatal Yoga assertion fails.
#endregion

#region Design
// - Ports yoga/debug/AssertFatal.h and AssertFatal.cpp (assertFatal, assertFatalWithNode, assertFatalWithConfig, fatalWithMessage).
// - YogaAssertException corresponds to the std::logic_error from fatalWithMessage. C++ may terminate when exceptions are disabled; C# always throws.
#endregion

namespace TimeWarp.Flexbox;

public class YogaAssertException : Exception
{
  public YogaAssertException()
  {
  }

  public YogaAssertException(string message) : base(message)
  {
  }

  public YogaAssertException(string message, Exception innerException) : base(message, innerException)
  {
  }
}

internal static class YogaAssert
{
  [DoesNotReturn]
  public static void FatalWithMessage(string message) =>
    throw new YogaAssertException(message);

  public static void Assert([DoesNotReturnIf(false)] bool condition, string message)
  {
    if (!condition)
    {
      YogaLog.Log(LogLevel.Fatal, message);
      FatalWithMessage(message);
    }
  }

  public static void Assert(Node? node, [DoesNotReturnIf(false)] bool condition, string message)
  {
    if (!condition)
    {
      YogaLog.Log(node, LogLevel.Fatal, message);
      FatalWithMessage(message);
    }
  }

  public static void Assert(Config? config, [DoesNotReturnIf(false)] bool condition, string message)
  {
    if (!condition)
    {
      YogaLog.Log(config, LogLevel.Fatal, message);
      FatalWithMessage(message);
    }
  }
}
