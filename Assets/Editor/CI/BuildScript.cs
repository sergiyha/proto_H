using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;
using Utils;

public class BuildAndPublishWindow : OdinEditorWindow
{
	#region Common Build

	public bool DeleteDoNotShipFolder = true;
	private static string _prefsKey_PreviousBuildFolderLocation = "_prefsKey_PreviousBuildFolderLocation";
	private static string _doNotShipFolderName;
	private static string _doNotShipBurstFolder;
	private static string _appDirParent = Directory.GetParent(Directory.GetCurrentDirectory()).FullName;
	private static string _currDirPath = Directory.GetCurrentDirectory();
	private static string _buildScenesFolder = Path.Combine(_currDirPath, $"Assets\\Scenes\\Build");
	private static string EntranceSceneName = "EntranceScene";
	[SerializeField] private bool _includeAppIdTxt = false;

	[MenuItem("Tools/Build And Publish Window")]
	private static void OpenWindow()
	{
		GetWindow<BuildAndPublishWindow>().Show();
	}

	[Button]
	private void Build()
	{
		Build(out _, _includeAppIdTxt, DeleteDoNotShipFolder);
	}

	private bool Build(out string pathToBuild, bool includeAppIdTxt = false, bool deleteDoNotShipFolder = false)
	{
		_doNotShipFolderName = $"{Application.productName}_BackUpThisFolder_ButDontShipItWithYourGame";
		_doNotShipBurstFolder = $"{Application.productName}_BurstDebugInformation_DoNotShip";
		var previousBuildPath = PlayerPrefs.GetString(_prefsKey_PreviousBuildFolderLocation);

		pathToBuild = EditorUtility.SaveFolderPanel("Choose Location of Built Game", previousBuildPath, "");

		if (string.IsNullOrEmpty(pathToBuild))
		{
			Debug.LogError("Aborted!");
			return false;
		}

		if (previousBuildPath != pathToBuild)
		{
			PlayerPrefs.SetString(_prefsKey_PreviousBuildFolderLocation, pathToBuild);
		}

		Utils.IO.EmptyFolder(pathToBuild);
		var locationPathName = pathToBuild + $"/{Application.productName}.exe";

		var buildInfo = BuildPipeline.BuildPlayer(new BuildPlayerOptions
		{
			scenes = GetBuildScenes().ToArray(),

			target = BuildTarget.StandaloneWindows64,
			options = BuildOptions.None,
			//options = BuildOptions.ConnectWithProfiler | BuildOptions.Development  | BuildOptions.EnableDeepProfilingSupport,
			locationPathName = locationPathName
		});
		EditorUtility.RevealInFinder(locationPathName);
		Debug.LogError(buildInfo.SummarizeErrors());
		Debug.LogError(
			$"Build result: {buildInfo.summary.result} / Total time: {buildInfo.summary.totalTime.Minutes} min / Errors: {buildInfo.summary.totalErrors} ");
		if (includeAppIdTxt)
		{
			Utils.IO.WriteSimpleFile($"{pathToBuild}\\steam_appid.txt", _appID, true);
		}

		if (deleteDoNotShipFolder)
		{
			bool processOccupied = true;

			while (processOccupied)
			{
				try
				{
					Utils.IO.TryDeleteDirectory($"{pathToBuild}\\{_doNotShipFolderName}");
					Utils.IO.TryDeleteDirectory($"{pathToBuild}\\{_doNotShipBurstFolder}");
					processOccupied = false;
				}
				catch (Exception e)
				{
					Debug.LogError(e);
				}
			}
		}

		return buildInfo.summary.result is not (BuildResult.Failed or BuildResult.Cancelled);
	}

	private List<string> GetBuildScenes()
	{
		var scenes = Directory.GetFiles(_buildScenesFolder, "*.unity").Select(path => path.Replace(_currDirPath + "\\", string.Empty)).ToList();
		var entranceScenePath = scenes.FirstOrDefault(s => s.Contains(EntranceSceneName));
		if (scenes.Remove(entranceScenePath))
		{
			scenes.Insert(0, entranceScenePath); //make entrance scene first
		}
		else
		{
			Debug.LogError($"Entrance scene not found: {EntranceSceneName}");
		}

		return scenes;
	}

	#endregion

	#region Steam

	private static List<string> _steamBranches = new() { "playtest" };
	private static List<string> _steamDepots = new() { "2807301" };

	private static string _contentBuilderPath = Path.Combine(_appDirParent, $"Steamworks_sdk\\tools\\ContentBuilder\\");
	private static string _steamcmdPath = Path.Combine(_contentBuilderPath, $"builder\\steamcmd.exe");
	private static string _appBuildVdfPath = Path.Combine(_contentBuilderPath, $"scripts\\app_build.vdf");
	private static string _depotContentPath = Path.Combine(_contentBuilderPath, $"content\\windows_content");
	private static string _outputSteamBuildLogs = Path.Combine(_contentBuilderPath, $"output");


	[FoldoutGroup("Steam Settings")] [ValueDropdown("_steamDepots")]
	public string DepoID = _steamDepots.First();

	[FoldoutGroup("Steam Settings")] [ValueDropdown("_steamBranches")]
	public string Branch = _steamBranches.First();

	[FoldoutGroup("Steam Settings")] public bool PreviewBuild = false;
	[FoldoutGroup("Steam Settings")] private string _appID = "2807300";

	[FoldoutGroup("Steam Settings")]
	[Button]
	private void SteamBuild()
	{
		var isBuilt = Build(out var pathToBuild, false, true);
		if (isBuilt)
			PostBuildToSteam(pathToBuild);
	}


	private string ConstructSteamScriptBody()
	{
		var nowTime = DateTime.Now.ToString("h:mm:ss tt");
		var branchName = Git.GetGitParse(Directory.GetCurrentDirectory(), "--abbrev-ref", "HEAD");
		var commitHash = Git.GetGitParse(Directory.GetCurrentDirectory(), "", "HEAD");
		var previewBuild = PreviewBuild ? 1 : 0;

		return "\"AppBuild\"\n" +
		       "{\n" +
		       $"\t\"AppID\" \"{_appID}\" // your AppID\n" +
		       $"\t\"Desc\" \"Build created time: {nowTime} / Branch: {branchName} / LastHash: {commitHash} \" // internal description for this build\n" +
		       "\n" +
		       "\t\"ContentRoot\" \"..\\content\\\" // root content folder, relative to location of this file\n" +
		       "\t\"BuildOutput\" \"..\\output\\\" // build output folder for build logs and build cache files\n" +
		       $"\t\"SetLive\" \"{Branch}\"\n" +
		       $"\t\"Preview\" \"{previewBuild}\"\n" +
		       "\t\"Depots\"\n" +
		       "\t{\n" +
		       $"\t\t\"{DepoID}\" // your DepotID\n" +
		       "\t\t{\n" +
		       "\t\t\t\"FileMapping\"\n" +
		       "\t\t\t{\n" +
		       "\t\t\t\t\"LocalPath\" \".\\windows_content\\*\" // all files from contentroot folder\n" +
		       "\t\t\t\t\"DepotPath\" \".\" // mapped into the root of the depot\n" +
		       "\t\t\t\t\"recursive\" \"1\" // include all subfolders\n" +
		       "\t\t\t}\n" +
		       "\t\t}\n" +
		       "\t}\n" +
		       "}";
	}

	private void CreateSteamBuildScriptVdf()
	{
		var scriptBody = ConstructSteamScriptBody();
		if (File.Exists(_appBuildVdfPath))
		{
			File.Delete(_appBuildVdfPath);
		}

		using (File.Create(_appBuildVdfPath))
		{
		}

		File.WriteAllText(_appBuildVdfPath, scriptBody);
	}

	private void ReadSteamBuildOutputLogs()
	{
		DirectoryInfo dirInfo = new DirectoryInfo(_outputSteamBuildLogs);
		foreach (var fileInfo in dirInfo.GetFiles())
		{
			var fileName = fileInfo.Name;
			var content = File.ReadAllText(fileInfo.FullName);
			Debug.Log($"Output Logs. \n" +
			          $" File: {fileName} \n" +
			          $"Content: {content}");
		}

		if (dirInfo.GetFiles().Length == 0) Debug.Log("Nothing to read in steam build logs!");
	}

	private void PostBuildToSteam(string pathToBuiltProject)
	{
		Utils.IO.EmptyFolder(_outputSteamBuildLogs);

		Utils.IO.TryDeleteDirectory(_depotContentPath);

		Utils.IO.CopyFilesRecursively(pathToBuiltProject, _depotContentPath, new[] { _doNotShipFolderName, _doNotShipBurstFolder });
		CreateSteamBuildScriptVdf();
		// start the steam upload
		var startInfo = new ProcessStartInfo
		{
			FileName = $"{_steamcmdPath}",
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			UseShellExecute = false,
			Arguments = "+login sega_builds " +
			            $"+run_app_build \"{_appBuildVdfPath}\" " +
			            "+quit"
		};

		using var steamBuildScript = Process.Start(startInfo);

		if (steamBuildScript == null)
		{
			Debug.LogError($"Process failed to start. {startInfo.FileName}");
			return;
		}

		Debug.Log($"Steam builder started: {steamBuildScript.StartInfo.FileName}");

		steamBuildScript.WaitForExit();
		var output = steamBuildScript.StandardOutput.ReadToEnd();
		var error = steamBuildScript.StandardError.ReadToEnd();

		if (!string.IsNullOrEmpty(error))
			Debug.LogError($"Steam builder error: {error}");
		else
			Debug.Log($"Steam builder completed. {output}");

		ReadSteamBuildOutputLogs();
	}

	#endregion
}