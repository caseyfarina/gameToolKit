using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Draws the "Called by" foldout at the bottom of EGTK Inspectors. It answers "what makes this
/// happen?" by listing every event in the open scenes that calls the selected component.
///
/// Custom editors add it with one line at the end of OnInspectorGUI:
/// <code>EGTKCalledBy.Draw(this);</code>
/// Components without a custom editor get it from EGTKDefaultEditor.
/// </summary>
public static class EGTKCalledBy
{
    /// <summary>How a row's status line should look.</summary>
    public enum Status { None, Fired, Warning, Broken }

    /// <summary>One line of the list. Identical callers, such as twelve coins, share a row.</summary>
    public sealed class Row
    {
        public string Title;
        public string Detail;
        public string Tooltip;
        public string StatusText;
        public Status Status;
        public GameObject[] Objects;
    }

    private const string ExpandedKey = "EGTK.CalledBy.Expanded";
    private const double PlayModeRepaintInterval = 0.25;

    private static readonly Regex CopySuffix = new Regex(@"(\s*\(\d+\)|\(Clone\))+$", RegexOptions.Compiled);
    private static readonly Color BrokenColor = new Color(0.9f, 0.25f, 0.2f);
    private static readonly Color WarningColor = new Color(0.85f, 0.55f, 0.1f);
    private static readonly Color FiredColor = new Color(0.25f, 0.65f, 0.3f);

    // Rows are built once per Layout pass: IMGUI breaks if the Repaint pass sees different ones.
    private static readonly Dictionary<Editor, List<Row>> RowsByEditor = new Dictionary<Editor, List<Row>>();
    private static readonly HashSet<Editor> WaitingToRepaint = new HashSet<Editor>();
    private static double nextRepaintTime;
    private static GUIStyle statusStyle;

    /// <summary>Whether the foldout is open. Shared by all components and remembered.</summary>
    public static bool IsExpanded
    {
        get => EditorPrefs.GetBool(ExpandedKey, true);
        private set => EditorPrefs.SetBool(ExpandedKey, value);
    }

    /// <summary>Draws the foldout. Call last in OnInspectorGUI.</summary>
    public static void Draw(Editor editor)
    {
        // Prefab assets in the Project window belong to no scene, so nothing can call them yet.
        if (editor.targets.Length != 1 || !(editor.target is MonoBehaviour component) ||
            !component.gameObject.scene.IsValid()) return;

        if (Event.current.type == EventType.Layout)
        {
            foreach (Editor closed in RowsByEditor.Keys.Where(e => e == null).ToList()) RowsByEditor.Remove(closed);
            RowsByEditor[editor] = BuildRows(component);
            if (Application.isPlaying) RepaintSoon(editor);
        }
        if (!RowsByEditor.TryGetValue(editor, out List<Row> rows)) return;

        EditorGUILayout.Space();
        bool expanded = IsExpanded;
        bool nowExpanded = EditorGUILayout.Foldout(expanded, $"Called by ({rows.Count})", true, EditorStyles.foldoutHeader);
        if (nowExpanded != expanded) IsExpanded = nowExpanded;
        if (!expanded) return;

        if (rows.Count == 0)
        {
            EditorGUILayout.LabelField("No event in the open scenes calls this component. It may still run by itself or from code.",
                EditorStyles.wordWrappedMiniLabel);
            return;
        }
        foreach (Row row in rows) DrawRow(row, component.gameObject);
    }

    /// <summary>Builds the rows for a component, merging identical callers.</summary>
    public static List<Row> BuildRows(MonoBehaviour component)
    {
        var rows = new List<Row>();
        var groups = EGTKEventScanner.GetCallsTo(component)
            .Where(call => call.Source != null)
            .GroupBy(call => (
                IsSelf: call.Source.gameObject == component.gameObject,
                Name: CopySuffix.Replace(call.Source.name, ""),
                Type: call.Source.GetType(),
                call.EventLabel,
                call.CallText,
                Problem: DescribeProblem(call)));

        foreach (var group in groups)
        {
            GameObject[] objects = group.Select(call => call.Source.gameObject).Distinct().ToArray();

            string title = objects.Length == 1 ? objects[0].name : $"{group.Key.Name} × {objects.Length} objects";
            if (group.Key.IsSelf) title += " (this object)";

            var row = new Row
            {
                Title = title,
                Detail = $"{group.Key.EventLabel} → {group.Key.CallText}",
                Tooltip = $"Sent by the {group.Key.Type.Name} component",
                Objects = objects,
                Status = group.Key.Problem.Status,
                StatusText = group.Key.Problem.Text
            };

            string fired = row.Status == Status.Broken ? null : DescribeLastFired(group);
            if (fired != null)
            {
                row.StatusText = row.Status == Status.None ? fired : $"{row.StatusText}, {fired.ToLowerInvariant()}";
                if (row.Status == Status.None) row.Status = Status.Fired;
            }
            rows.Add(row);
        }
        return rows.OrderBy(row => row.Title, System.StringComparer.OrdinalIgnoreCase).ToList();
    }

    private static (Status Status, string Text) DescribeProblem(EGTKEventCall call)
    {
        if (string.IsNullOrEmpty(call.MethodName)) return (Status.Broken, "No function chosen");
        if (call.IsMethodMissing) return (Status.Broken, "This function no longer exists");
        if (call.CallState == UnityEventCallState.Off) return (Status.Warning, "This call is set to Off");
        if (!call.Source.gameObject.activeInHierarchy) return (Status.Warning, "Caller is inactive");
        if (!call.Source.enabled) return (Status.Warning, "Caller is disabled");
        return (Status.None, null);
    }

    private static string DescribeLastFired(IEnumerable<EGTKEventCall> calls)
    {
        if (!Application.isPlaying) return null;
        double? latest = calls.Where(call => call.CallState != UnityEventCallState.Off)
            .Min(call => EGTKEventFireTracker.SecondsSinceFired(call.Event));
        if (latest == null) return null;
        if (latest < 1) return "Fired just now";
        return latest < 60 ? $"Fired {(int)latest} s ago" : $"Fired {(int)(latest / 60)} min ago";
    }

    private static void DrawRow(Row row, GameObject self)
    {
        using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(new GUIContent(row.Title, row.Tooltip), EditorStyles.boldLabel);
                bool isOnlySelf = row.Objects.Length == 1 && row.Objects[0] == self;
                if (!isOnlySelf && EditorGUILayout.LinkButton(row.Objects.Length > 1 ? "Select all" : "Select"))
                {
                    Selection.objects = row.Objects;
                    EditorGUIUtility.PingObject(row.Objects[0]);
                }
            }
            EditorGUILayout.LabelField(new GUIContent(row.Detail, row.Tooltip), EditorStyles.wordWrappedLabel);

            if (row.Status == Status.None) return;
            if (statusStyle == null) statusStyle = new GUIStyle(EditorStyles.wordWrappedMiniLabel);
            SetTextColor(statusStyle, row.Status == Status.Broken ? BrokenColor
                : row.Status == Status.Warning ? WarningColor : FiredColor);
            EditorGUILayout.LabelField(row.StatusText, statusStyle);
        }
    }

    private static void SetTextColor(GUIStyle style, Color color)
    {
        style.normal.textColor = color;
        style.hover.textColor = color;
    }

    // Keeps "fired 2 s ago" counting without redrawing the Inspector every frame.
    private static void RepaintSoon(Editor editor)
    {
        if (WaitingToRepaint.Count == 0)
        {
            nextRepaintTime = EditorApplication.timeSinceStartup + PlayModeRepaintInterval;
            EditorApplication.update += RepaintWhenDue;
        }
        WaitingToRepaint.Add(editor);
    }

    private static void RepaintWhenDue()
    {
        if (EditorApplication.timeSinceStartup < nextRepaintTime) return;
        EditorApplication.update -= RepaintWhenDue;

        Editor[] due = WaitingToRepaint.ToArray();
        WaitingToRepaint.Clear();
        foreach (Editor editor in due)
            if (editor != null) editor.Repaint();
    }
}
