using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// EGTK > Zip Project for Help: saves the whole project as one zip on the Desktop, so a student
/// who is stuck can send it. Library and the other folders Unity rebuilds are left out.
/// </summary>
public static class EGTKZipProject
{
    // Everything Unity needs to open a project. All other folders are rebuilt or personal.
    static readonly string[] Folders = { "Assets", "Packages", "ProjectSettings" };
    const string Title = "Zip Project for Help";

    [MenuItem("EGTK/" + Title)]
    static void ZipProject()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog(Title, "Your game is playing. Press the Play button to stop it, then try again.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        AssetDatabase.SaveAssets();

        string project = Path.GetDirectoryName(Application.dataPath);
        string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        if (!Directory.Exists(desktop)) desktop = Path.GetDirectoryName(project);
        string zipPath = Path.Combine(desktop, $"{Path.GetFileName(project)} {DateTime.Now:yyyy-MM-dd HHmmss}.zip");

        try
        {
            bool finished = WriteZip(project, zipPath, (file, done) =>
                EditorUtility.DisplayCancelableProgressBar(Title, file, done));
            EditorUtility.ClearProgressBar();
            if (!finished) return;

            EditorUtility.RevealInFinder(zipPath);
            EditorUtility.DisplayDialog(Title,
                $"Your project is zipped and ready to send:\n\n{zipPath}\n\nSize: {EditorUtility.FormatBytes(new FileInfo(zipPath).Length)}", "OK");
        }
        catch (Exception e)
        {
            EditorUtility.ClearProgressBar();
            Debug.LogException(e);
            EditorUtility.DisplayDialog(Title, $"The zip could not be made, so there is nothing to send yet.\n\n{e.Message}", "OK");
        }
    }

    /// <summary>
    /// Writes the zip. onProgress gets the current file and 0-1 progress, and returns true to cancel.
    /// Returns false if cancelled. A cancelled or failed zip is deleted, so a partial one is never sent.
    /// </summary>
    static bool WriteZip(string project, string zipPath, Func<string, float, bool> onProgress)
    {
        // Names starting with a dot (.git, .DS_Store) are ignored by Unity.
        string[] files = Folders
            .Select(folder => Path.Combine(project, folder))
            .Where(Directory.Exists)
            .SelectMany(folder => Directory.GetFiles(folder, "*", SearchOption.AllDirectories))
            .Select(file => file.Substring(project.Length + 1).Replace('\\', '/'))
            .Where(file => !file.Contains("/."))
            .ToArray();

        // Unity does not reference System.IO.Compression.dll by default, and naming ZipArchive directly
        // would then stop every toolkit editor script from compiling. Loading it by name avoids that.
        Assembly compression = Assembly.Load("System.IO.Compression, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089");
        Type archiveType = compression.GetType("System.IO.Compression.ZipArchive", true);
        object createMode = Enum.Parse(compression.GetType("System.IO.Compression.ZipArchiveMode", true), "Create");
        MethodInfo createEntry = archiveType.GetMethod("CreateEntry", new[] { typeof(string) });
        MethodInfo openEntry = createEntry.ReturnType.GetMethod("Open", Type.EmptyTypes);

        string root = Path.GetFileName(project);
        bool complete = false;
        try
        {
            using (var output = new FileStream(zipPath, FileMode.Create))
            using (var archive = (IDisposable)Activator.CreateInstance(archiveType, output, createMode))
            {
                for (int i = 0; i < files.Length; i++)
                {
                    if (i % 20 == 0 && onProgress(files[i], (float)i / files.Length)) return false;

                    // Another program, or Unity itself, may have the file open.
                    using (var source = new FileStream(Path.Combine(project, files[i]), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                    using (var entry = (Stream)openEntry.Invoke(createEntry.Invoke(archive, new object[] { $"{root}/{files[i]}" }), null))
                        source.CopyTo(entry);
                }
            }
            complete = true;
            return true;
        }
        finally
        {
            if (!complete) File.Delete(zipPath);
        }
    }
}
