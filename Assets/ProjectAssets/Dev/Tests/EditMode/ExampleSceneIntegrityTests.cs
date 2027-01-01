using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;

/// <summary>
/// Guards the shipped example scenes against problems that load without an error:
/// event calls that lost their target or method, and assets a Package Manager install
/// does not contain.
///
/// Reads the scene files as text, so no scene is opened. The EGTK > Audit Example Scenes
/// menu item does the fuller in-editor version of these checks, including prefab instances.
/// </summary>
public class ExampleSceneIntegrityTests
{
    private const string PackageRoot = "Assets/eventGameToolKit/";
    private const string SceneFolder = PackageRoot + "ExampleScenes";

    private static readonly Regex CallPattern = new Regex(
        @"- m_Target: \{fileID: (?<target>-?\d+)[^}]*\}\s+" +
        @"m_TargetAssemblyTypeName: (?<type>[^\r\n]*)\s+" +
        @"m_MethodName: (?<method>[^\r\n]*)",
        RegexOptions.Compiled);

    private static IEnumerable<string> Scenes()
    {
        return Directory.GetFiles(SceneFolder, "*.unity").Select(p => p.Replace('\\', '/')).OrderBy(p => p);
    }

    [Test]
    public void EventCalls_HaveATargetAndAnExistingMethod([ValueSource(nameof(Scenes))] string scene)
    {
        var problems = new List<string>();
        foreach (Match m in CallPattern.Matches(File.ReadAllText(scene)))
        {
            string typeName = m.Groups["type"].Value.Trim();
            string method = m.Groups["method"].Value.Trim();

            if (m.Groups["target"].Value == "0")
            {
                problems.Add($"no target for {typeName}.{method}()");
                continue;
            }

            Type type = Type.GetType(typeName);
            if (type == null) continue; // Type moved assembly; Unity resolves it from the target itself
            bool exists = type.GetMember(method, MemberTypes.Method, BindingFlags.Instance | BindingFlags.Public).Length > 0;
            if (!exists) problems.Add($"{type.Name}.{method}() does not exist");
        }

        Assert.IsEmpty(problems, $"{scene}\n" + string.Join("\n", problems));
    }

    [Test]
    public void Assets_AllShipWithThePackage([ValueSource(nameof(Scenes))] string scene)
    {
        string[] outside = AssetDatabase.GetDependencies(scene, true)
            .Where(d => d.StartsWith("Assets/"))
            .Where(d => !d.StartsWith(PackageRoot) && !d.StartsWith("Assets/TextMesh Pro/"))
            .Where(d => !d.EndsWith(".cs") && !d.EndsWith(".dll"))
            .ToArray();

        Assert.IsEmpty(outside, $"{scene} uses assets a student's install will not have:\n" + string.Join("\n", outside));
    }
}
