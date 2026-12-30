using Godot;

namespace Engine.Core;

/// <summary>
/// Writes lightweight diagnostic breadcrumbs and full crash stack traces directly beside the executable
/// (<c>logs/rebirth.log</c>), rotating at 512 KB so issues on remote/FTP test machines can be inspected directly.
/// </summary>
public static class GameLog
{
    private const long MaxBytes = 512 * 1024;
    private static readonly object Gate = new();
    private static bool _hooksInstalled;

    /// <summary>Full path to the active log file beside the executable.</summary>
    public static string LogPath
    {
        get
        {
            string exeDir = Path.GetDirectoryName(OS.GetExecutablePath()) ?? ".";
            return Path.Combine(exeDir, "logs", "rebirth.log");
        }
    }

    /// <summary>Installs process-wide unhandled exception hooks and records a session-start banner.</summary>
    public static void InstallHooks()
    {
        lock (Gate)
        {
            if (_hooksInstalled)
                return;
            _hooksInstalled = true;
        }

        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception ex)
                Error("UnhandledException", ex);
            else
                Write($"[FATAL] Unhandled non-exception: {args.ExceptionObject}");
        };

        System.Threading.Tasks.TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            Error("UnobservedTaskException", args.Exception);
        };

        Write($"=== SESSION START ({OS.GetName()}, PID {OS.GetProcessId()}) ===");
    }

    /// <summary>Appends a single timestamped line to <c>logs/rebirth.log</c>.</summary>
    /// <param name="message">The message to record.</param>
    public static void Write(string message)
    {
        try
        {
            string path = LogPath;
            string? dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            lock (Gate)
            {
                if (File.Exists(path) && new FileInfo(path).Length > MaxBytes)
                {
                    string prev = Path.Combine(dir ?? ".", "rebirth.prev.log");
                    File.Move(path, prev, overwrite: true);
                }

                string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}{System.Environment.NewLine}";
                File.AppendAllText(path, line);
            }
        }
        catch
        {
            // Never let logging itself crash the game.
        }
    }

    /// <summary>Logs an exception with full stack trace and optional context.</summary>
    /// <param name="context">Where the error happened.</param>
    /// <param name="exception">The thrown exception.</param>
    public static void Error(string context, Exception exception)
    {
        Write($"[ERROR] {context}: {exception}");
    }
}
