using System.Diagnostics;
using UnityEngine;

namespace Utils
{
    public static class Git
    {
        public static string GetGitParse(string repositoryPath, string revParseOptions, string branchName)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo("git.exe")
            {
                UseShellExecute = false,
                WorkingDirectory = repositoryPath,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                CreateNoWindow = true,
                Arguments = $"rev-parse {revParseOptions} {branchName}"
            };
            using var process = Process.Start(startInfo);
            string data = process.StandardOutput.ReadLine();
            return data;
        }
    }
}
