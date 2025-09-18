using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace Compat
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Windows Compatibility Tool v2.0");
            Console.WriteLine("===================================");
            Console.WriteLine("Compatible with Windows XP and later");
            Console.WriteLine();

            if (args.Length == 0 || args.Contains("/?") || args.Contains("-h") || args.Contains("--help"))
            {
                ShowUsage();
                return;
            }

            try
            {
                var options = ParseArguments(args);
                if (options == null)
                {
                    Console.WriteLine("Error: Invalid arguments provided.");
                    ShowUsage();
                    Environment.Exit(1);
                }

                Console.WriteLine("Target executable: " + options.ExecutablePath);
                Console.WriteLine("Spoofed Windows version: " + options.WindowsVersion);
                Console.WriteLine();

                if (!File.Exists(options.ExecutablePath))
                {
                    Console.WriteLine("Error: Executable not found at '" + options.ExecutablePath + "'");
                    Environment.Exit(1);
                }

                LaunchWithCompatibility(options);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                Environment.Exit(1);
            }
        }

        private static void ShowUsage()
        {
            Console.WriteLine("Usage: compat.exe /e <executable_path> /v <windows_version> [options]");
            Console.WriteLine();
            Console.WriteLine("Parameters:");
            Console.WriteLine("  /e <path>     Path to the executable to run");
            Console.WriteLine("  /v <version>  Windows version to spoof (vista, 7, 8, 10, 11)");
            Console.WriteLine("  /?            Show this help message");
            Console.WriteLine();
            Console.WriteLine("Examples:");
            Console.WriteLine("  compat.exe /e \"C:\\Program Files\\Test\\test.exe\" /v 11");
            Console.WriteLine("  compat.exe /e \"C:\\Windows\\System32\\notepad.exe\" /v 10");
            Console.WriteLine("  compat.exe /e \"C:\\Program Files\\App\\app.exe\" /v 7");
            Console.WriteLine();
            Console.WriteLine("Supported Windows versions:");
            Console.WriteLine("  vista   Windows Vista (Build 6000)");
            Console.WriteLine("  7       Windows 7 (Build 7601)");
            Console.WriteLine("  8       Windows 8 (Build 9200)");
            Console.WriteLine("  10      Windows 10 (Build 19041)");
            Console.WriteLine("  11      Windows 11 (Build 22000)");
            Console.WriteLine();
            Console.WriteLine("Note: This tool works on Windows XP SP3 and later systems.");
        }

        private static CompatOptions ParseArguments(string[] args)
        {
            string executablePath = null;
            string windowsVersion = null;

            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i].ToLower())
                {
                    case "/e":
                        if (i + 1 < args.Length)
                        {
                            executablePath = args[++i];
                        }
                        break;
                    case "/v":
                        if (i + 1 < args.Length)
                        {
                            windowsVersion = args[++i];
                        }
                        break;
                }
            }

            if (string.IsNullOrEmpty(executablePath) || string.IsNullOrEmpty(windowsVersion))
            {
                return null;
            }

            var supportedVersions = new[] { "vista", "7", "8", "10", "11" };
            if (!supportedVersions.Contains(windowsVersion.ToLower()))
            {
                Console.WriteLine("Error: Supported Windows versions are: vista, 7, 8, 10, 11");
                return null;
            }

            return new CompatOptions
            {
                ExecutablePath = executablePath,
                WindowsVersion = windowsVersion.ToLower()
            };
        }

        private static void LaunchWithCompatibility(CompatOptions options)
        {
            Console.WriteLine("Setting up compatibility environment...");

            try
            {
                Console.WriteLine("Launching application with compatibility settings...");

                // Use Process.Start with environment variables
                var processStartInfo = new ProcessStartInfo
                {
                    FileName = options.ExecutablePath,
                    UseShellExecute = false,
                    CreateNoWindow = false
                };

                // Add compatibility environment variables based on target version
                var compatLayer = GetCompatibilityLayer(options.WindowsVersion);
                var buildNumber = GetBuildNumber(options.WindowsVersion);
                var majorVersion = GetMajorVersion(options.WindowsVersion);
                var minorVersion = GetMinorVersion(options.WindowsVersion);

                // Set compatibility environment variables
                processStartInfo.EnvironmentVariables["__COMPAT_LAYER"] = compatLayer;
                processStartInfo.EnvironmentVariables["__MS_COMPAT_LEVEL"] = buildNumber;
                processStartInfo.EnvironmentVariables["WINDOWS_VERSION"] = options.WindowsVersion.ToUpper();
                processStartInfo.EnvironmentVariables["WINDOWS_BUILD"] = buildNumber;
                processStartInfo.EnvironmentVariables["WINDOWS_MAJOR_VERSION"] = majorVersion;
                processStartInfo.EnvironmentVariables["WINDOWS_MINOR_VERSION"] = minorVersion;
                
                // Set processor architecture for compatibility
                processStartInfo.EnvironmentVariables["PROCESSOR_ARCHITECTURE"] = "x86";

                var process = Process.Start(processStartInfo);
                
                if (process != null)
                {
                    Console.WriteLine("Process started successfully with PID: " + process.Id);
                    Console.WriteLine("Application is running with compatibility layer: " + compatLayer);
                    Console.WriteLine("Spoofed Windows version: " + options.WindowsVersion.ToUpper() + " (Build " + buildNumber + ")");
                    Console.WriteLine();
                    Console.WriteLine("The application is now running with spoofed Windows version information.");
                    Console.WriteLine("Press any key to exit (this will not terminate the launched application)...");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("Failed to start the process.");
                    Environment.Exit(1);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error launching application: " + ex.Message);
                
                // Fallback to simple process start
                Console.WriteLine("Attempting fallback launch without compatibility layer...");
                try
                {
                    Process.Start(options.ExecutablePath);
                    Console.WriteLine("Application launched in fallback mode.");
                    Console.WriteLine("Note: Compatibility layer may not be active in fallback mode.");
                }
                catch (Exception fallbackEx)
                {
                    Console.WriteLine("Fallback launch failed: " + fallbackEx.Message);
                    Environment.Exit(1);
                }
            }
        }

        private static string GetCompatibilityLayer(string windowsVersion)
        {
            switch (windowsVersion.ToLower())
            {
                case "vista":
                    return "VISTARTM";
                case "7":
                    return "WIN7RTM";
                case "8":
                    return "WIN8RTM";
                case "10":
                    return "WIN10RTM";
                case "11":
                    return "WIN10RTM WIN11";
                default:
                    return "WIN7RTM";
            }
        }

        private static string GetBuildNumber(string windowsVersion)
        {
            switch (windowsVersion.ToLower())
            {
                case "vista":
                    return "6000";
                case "7":
                    return "7601";
                case "8":
                    return "9200";
                case "10":
                    return "19041";
                case "11":
                    return "22000";
                default:
                    return "7601";
            }
        }

        private static string GetMajorVersion(string windowsVersion)
        {
            switch (windowsVersion.ToLower())
            {
                case "vista":
                    return "6";
                case "7":
                    return "6";
                case "8":
                    return "6";
                case "10":
                    return "10";
                case "11":
                    return "10";
                default:
                    return "6";
            }
        }

        private static string GetMinorVersion(string windowsVersion)
        {
            switch (windowsVersion.ToLower())
            {
                case "vista":
                    return "0";
                case "7":
                    return "1";
                case "8":
                    return "2";
                case "10":
                    return "0";
                case "11":
                    return "0";
                default:
                    return "1";
            }
        }
    }

    public class CompatOptions
    {
        public string ExecutablePath { get; set; }
        public string WindowsVersion { get; set; }

        public CompatOptions()
        {
            ExecutablePath = string.Empty;
            WindowsVersion = string.Empty;
        }
    }
}
