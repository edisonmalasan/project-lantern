using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Lantern.Editor
{
    /// <summary>Builds the Windows game from the command line. Run it through tools/build.py, which also makes the zip.</summary>
    public static class PlaytestBuild
    {
        public static void Release() => Build(BuildOptions.None);

        /// <summary>Also reads the -lantern-play and -lantern-join options. Not for friends.</summary>
        public static void Development() => Build(BuildOptions.Development);

        private static void Build(BuildOptions options)
        {
            string[] args = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(args, "-lanternExe");
            if (at < 0 || at + 1 >= args.Length)
                throw new BuildFailedException("[Lantern] Say where to build: -lanternExe PATH. Use tools/build.py.");

            BuildSummary summary = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = args[at + 1],
                target = BuildTarget.StandaloneWindows64,
                options = options,
            }).summary;

            // BuildPlayer returns normally when a build fails. Throwing makes Unity exit with an error code.
            if (summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"[Lantern] Build {summary.result} with {summary.totalErrors} errors.");

            Debug.Log($"[Lantern] Build succeeded in {summary.totalTime.TotalSeconds:F0} seconds.");
        }
    }
}
