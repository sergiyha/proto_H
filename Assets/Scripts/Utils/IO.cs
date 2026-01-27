using System.IO;
using System.Linq;
using UnityEngine;

namespace Utils
{
	public static class IO
	{
		public static void WriteSimpleFile(string path, string text, bool replace = false)
		{
			//if (File.Exists(path))
			//{
			if (replace)
			{
				if (File.Exists(path))
					File.Delete(path);
			}
			else
			{
				if (File.Exists(path))
				{
					Debug.LogError($"File: {path} already exists");
					return;
				}
			}

			using (File.Create(path))
			{
			}

			File.WriteAllText(path, text);
			
		}

		public static void EmptyFolder(string path)
		{
			DirectoryInfo di = new DirectoryInfo(path);

			foreach (FileInfo file in di.GetFiles())
			{
				file.Delete();
			}

			foreach (DirectoryInfo dir in di.GetDirectories())
			{
				dir.Delete(true);
			}
		}

		public static bool TryDeleteDirectory(string path, bool recursive = true)
		{
			if (!Directory.Exists(path)) return false;
			Directory.Delete(path, recursive);
			return true;
		}

		/// <summary>
		/// Src: https://stackoverflow.com/questions/58744/copy-the-entire-contents-of-a-directory-in-c-sharp
		/// </summary>
		/// <param name="sourcePath"></param>
		/// <param name="targetPath"></param>
		public static void CopyFilesRecursively(string sourcePath, string targetPath, string[] excludeDirectories = null)
		{
			// Now Create all of the directories
			foreach (string dirPath in Directory.GetDirectories(sourcePath, "*", SearchOption.AllDirectories))
			{
				if (excludeDirectories != null && excludeDirectories.Any(exDir => dirPath.Contains(exDir))) continue;

				Directory.CreateDirectory(dirPath.Replace(sourcePath, targetPath));
			}

			// Copy all the files & Replaces any files with the same name
			foreach (string filePath in Directory.GetFiles(sourcePath, "*.*", SearchOption.AllDirectories))
			{
				if (excludeDirectories != null && excludeDirectories.Any(exDir => filePath.Contains(exDir))) continue;
				File.Copy(filePath, filePath.Replace(sourcePath, targetPath), true);
			}
		}
	}
}