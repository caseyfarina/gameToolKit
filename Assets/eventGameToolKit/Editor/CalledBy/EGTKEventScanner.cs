using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using Object = UnityEngine.Object;

/// <summary>
/// One connection made in the Inspector: an event on one component calling a function on another object.
/// </summary>
public sealed class EGTKEventCall
{
    /// <summary>The component that owns the event.</summary>
    public MonoBehaviour Source;
    /// <summary>The live event, used in Play mode to notice when it fires.</summary>
    public UnityEventBase Event;
    /// <summary>Event name as students read it in the Inspector, e.g. "On Trigger Enter Event".</summary>
    public string EventLabel;
    /// <summary>The object being called. Null when the event has lost its target.</summary>
    public Object Target;
    /// <summary>Raw method name. Empty when the dropdown still says "No Function".</summary>
    public string MethodName;
    /// <summary>The call as readable text, e.g. "Increment(1)".</summary>
    public string CallText;
    /// <summary>The Off / Editor And Runtime / Runtime Only setting on the event row.</summary>
    public UnityEventCallState CallState;
    /// <summary>True when the target exists but has no function matching this call.</summary>
    public bool IsMethodMissing;
}

/// <summary>
/// Finds every UnityEvent connection in the open scenes.
///
/// This class only collects data and draws nothing, so any tool that needs to know how a
/// scene is wired can share it. Results are cached until something in the editor changes.
///
/// Only connections made in the Inspector are found. Listeners added from code, such as a
/// PuzzleSwitchChecker watching its switches, are invisible to it.
/// </summary>
[InitializeOnLoad]
public static class EGTKEventScanner
{
    // Unity itself stops serializing nested classes at a depth of 10.
    private const int MaxDepth = 10;

    // Spawners change the hierarchy constantly in Play mode, so limit how often we rescan.
    private const double PlayModeRescanInterval = 0.5;

    private static readonly List<EGTKEventCall> NoCalls = new List<EGTKEventCall>();
    private static readonly Dictionary<Type, List<FieldInfo>> FieldsByType = new Dictionary<Type, List<FieldInfo>>();

    private static List<EGTKEventCall> calls = new List<EGTKEventCall>();
    private static Dictionary<Object, List<EGTKEventCall>> callsByTarget = new Dictionary<Object, List<EGTKEventCall>>();
    private static bool isStale = true;
    private static double lastScanTime;

    /// <summary>Raised after each scan with the full list of connections.</summary>
    public static event Action<IReadOnlyList<EGTKEventCall>> Scanned;

    static EGTKEventScanner()
    {
        EditorApplication.hierarchyChanged += MarkStale;
        EditorApplication.playModeStateChanged += _ =>
        {
            lastScanTime = double.NegativeInfinity; // Never delay the first scan of a play session.
            MarkStale();
        };
        Undo.undoRedoPerformed += MarkStale;
        ObjectChangeEvents.changesPublished += (ref ObjectChangeEventStream stream) => MarkStale();
        PrefabStage.prefabStageOpened += _ => MarkStale();
        PrefabStage.prefabStageClosing += _ => MarkStale();
    }

    /// <summary>Forces a fresh scan the next time connections are requested.</summary>
    public static void MarkStale() => isStale = true;

    /// <summary>Every connection in the open scenes, including ones with a missing target.</summary>
    public static IReadOnlyList<EGTKEventCall> GetAllCalls()
    {
        RefreshIfNeeded();
        return calls;
    }

    /// <summary>Every connection that calls the given object.</summary>
    public static IReadOnlyList<EGTKEventCall> GetCallsTo(Object target)
    {
        RefreshIfNeeded();
        return callsByTarget.TryGetValue(target, out List<EGTKEventCall> found) ? found : NoCalls;
    }

    private static void RefreshIfNeeded()
    {
        if (!isStale) return;

        double now = EditorApplication.timeSinceStartup;
        if (Application.isPlaying && now - lastScanTime < PlayModeRescanInterval) return;

        lastScanTime = now;
        isStale = false;
        calls = new List<EGTKEventCall>();
        callsByTarget = new Dictionary<Object, List<EGTKEventCall>>();

        foreach (MonoBehaviour source in FindSources()) CollectFrom(source);

        foreach (EGTKEventCall call in calls)
        {
            if (call.Target == null) continue;
            if (!callsByTarget.TryGetValue(call.Target, out List<EGTKEventCall> list))
                callsByTarget[call.Target] = list = new List<EGTKEventCall>();
            list.Add(call);
        }

        Scanned?.Invoke(calls);
    }

    private static List<MonoBehaviour> FindSources()
    {
        // Includes inactive objects and, in Play mode, DontDestroyOnLoad objects.
        var sources = new List<MonoBehaviour>(
            Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None));

        // A prefab open for editing lives in its own scene, which the search above skips.
        PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
        if (stage != null && stage.prefabContentsRoot != null)
        {
            var known = new HashSet<MonoBehaviour>(sources);
            foreach (MonoBehaviour b in stage.prefabContentsRoot.GetComponentsInChildren<MonoBehaviour>(true))
                if (b != null && known.Add(b)) sources.Add(b);
        }
        return sources;
    }

    // ---- Finding events on a component ----

    private static void CollectFrom(MonoBehaviour source)
    {
        if (source == null || GetEventFields(source.GetType()).Count == 0) return;

        SerializedObject serialized = null;
        VisitFields(source, source.GetType(), "", "", 0, (unityEvent, path, label) =>
        {
            if (unityEvent.GetPersistentEventCount() == 0) return;

            if (serialized == null) serialized = new SerializedObject(source);
            SerializedProperty rows = serialized.FindProperty(path + ".m_PersistentCalls.m_Calls");
            if (rows == null) return;

            for (int i = 0; i < rows.arraySize; i++)
                calls.Add(ReadCall(source, unityEvent, label, rows.GetArrayElementAtIndex(i)));
        });
        serialized?.Dispose();
    }

    private static void VisitFields(object owner, Type type, string path, string label, int depth,
        Action<UnityEventBase, string, string> onEvent)
    {
        if (depth > MaxDepth) return;
        foreach (FieldInfo field in GetEventFields(type))
        {
            string fieldLabel = ObjectNames.NicifyVariableName(field.Name);
            VisitValue(field.GetValue(owner),
                path.Length == 0 ? field.Name : path + "." + field.Name,
                label.Length == 0 ? fieldLabel : label + " › " + fieldLabel,
                depth, onEvent);
        }
    }

    private static void VisitValue(object value, string path, string label, int depth,
        Action<UnityEventBase, string, string> onEvent)
    {
        if (value == null) return;

        if (value is UnityEventBase unityEvent)
        {
            onEvent(unityEvent, path, label);
        }
        else if (value is IList list)
        {
            for (int i = 0; i < list.Count; i++)
                VisitValue(list[i], $"{path}.Array.data[{i}]", $"{label} [{i}]", depth, onEvent);
        }
        else
        {
            VisitFields(value, value.GetType(), path, label, depth + 1, onEvent);
        }
    }

    /// <summary>Serialized fields on a type that are, or contain, a UnityEvent.</summary>
    private static List<FieldInfo> GetEventFields(Type type)
    {
        if (FieldsByType.TryGetValue(type, out List<FieldInfo> cached)) return cached;

        var fields = new List<FieldInfo>();
        FieldsByType[type] = fields; // Stored first so a self-referencing class cannot loop forever.

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public |
                                   BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        // Private fields on base classes are only returned by asking each base class directly.
        for (Type t = type; t != null && t != typeof(MonoBehaviour) && t != typeof(object); t = t.BaseType)
        {
            foreach (FieldInfo field in t.GetFields(flags))
            {
                if (field.IsInitOnly || field.IsNotSerialized) continue;
                if (!field.IsPublic && !field.IsDefined(typeof(SerializeField), false)) continue;
                if (CanHoldEvent(field.FieldType)) fields.Add(field);
            }
        }
        return fields;
    }

    private static bool CanHoldEvent(Type type)
    {
        if (type.IsArray) type = type.GetElementType();
        else if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
            type = type.GetGenericArguments()[0];

        if (typeof(UnityEventBase).IsAssignableFrom(type)) return true;
        if (type.IsPrimitive || type.IsEnum || type == typeof(string) || !type.IsSerializable) return false;
        if (typeof(Object).IsAssignableFrom(type)) return false;
        if (type.Namespace != null && type.Namespace.StartsWith("System")) return false;
        return GetEventFields(type).Count > 0;
    }

    // ---- Reading one row of an event ----

    private static EGTKEventCall ReadCall(MonoBehaviour source, UnityEventBase unityEvent, string label,
        SerializedProperty row)
    {
        var mode = (PersistentListenerMode)row.FindPropertyRelative("m_Mode").intValue;
        Object target = row.FindPropertyRelative("m_Target").objectReferenceValue;
        string method = row.FindPropertyRelative("m_MethodName").stringValue;
        SerializedProperty args = row.FindPropertyRelative("m_Arguments");

        return new EGTKEventCall
        {
            Source = source,
            Event = unityEvent,
            EventLabel = label,
            Target = target,
            MethodName = method,
            CallText = DescribeCall(method, mode, args, unityEvent),
            CallState = (UnityEventCallState)row.FindPropertyRelative("m_CallState").intValue,
            IsMethodMissing = target != null && !string.IsNullOrEmpty(method) &&
                              !MethodExists(target, method, mode, args, unityEvent)
        };
    }

    private static string DescribeCall(string method, PersistentListenerMode mode, SerializedProperty args,
        UnityEventBase unityEvent)
    {
        if (string.IsNullOrEmpty(method)) return "No Function";

        string value = "";
        switch (mode)
        {
            case PersistentListenerMode.Int:
                value = args.FindPropertyRelative("m_IntArgument").intValue.ToString();
                break;
            case PersistentListenerMode.Float:
                value = args.FindPropertyRelative("m_FloatArgument").floatValue.ToString("0.###");
                break;
            case PersistentListenerMode.Bool:
                value = args.FindPropertyRelative("m_BoolArgument").boolValue ? "true" : "false";
                break;
            case PersistentListenerMode.String:
                value = "\"" + args.FindPropertyRelative("m_StringArgument").stringValue + "\"";
                break;
            case PersistentListenerMode.Object:
                Object obj = args.FindPropertyRelative("m_ObjectArgument").objectReferenceValue;
                value = obj != null ? obj.name : "None";
                break;
            case PersistentListenerMode.EventDefined:
                if (GetArgumentTypes(unityEvent).Length > 0) value = "value from event";
                break;
        }

        // Properties such as "enabled" are stored as their setter method.
        return method.StartsWith("set_") ? $"{method.Substring(4)} = {value}" : $"{method}({value})";
    }

    private static bool MethodExists(Object target, string method, PersistentListenerMode mode,
        SerializedProperty args, UnityEventBase unityEvent)
    {
        // Mirrors UnityEventBase.FindMethod, which is what decides whether the call runs.
        Type[] types;
        switch (mode)
        {
            case PersistentListenerMode.EventDefined: types = GetArgumentTypes(unityEvent); break;
            case PersistentListenerMode.Int: types = new[] { typeof(int) }; break;
            case PersistentListenerMode.Float: types = new[] { typeof(float) }; break;
            case PersistentListenerMode.Bool: types = new[] { typeof(bool) }; break;
            case PersistentListenerMode.String: types = new[] { typeof(string) }; break;
            case PersistentListenerMode.Object:
                string typeName = args.FindPropertyRelative("m_ObjectArgumentAssemblyTypeName").stringValue;
                Type argumentType = string.IsNullOrEmpty(typeName) ? null : Type.GetType(typeName, false);
                types = new[] { argumentType ?? typeof(Object) };
                break;
            default: types = Type.EmptyTypes; break;
        }
        return UnityEventBase.GetValidMethodInfo(target, method, types) != null;
    }

    /// <summary>The types an event passes along, e.g. { int } for a UnityEvent&lt;int&gt;.</summary>
    internal static Type[] GetArgumentTypes(UnityEventBase unityEvent)
    {
        for (Type t = unityEvent.GetType(); t != null && t != typeof(UnityEventBase); t = t.BaseType)
            if (t.BaseType == typeof(UnityEventBase)) return t.GetGenericArguments();
        return Type.EmptyTypes;
    }
}
