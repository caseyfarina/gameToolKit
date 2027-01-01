using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using Object = UnityEngine.Object;

/// <summary>
/// Covers the "Called by" list: finding event connections, merging them into rows, and making
/// sure every toolkit component shows the list.
/// </summary>
public class CalledByTests
{
    /// <summary>A caller holding the event shapes the scanner has to reach.</summary>
    private class Caller : MonoBehaviour
    {
        [Serializable]
        public class Entry { public UnityEvent onChosen = new UnityEvent(); }

        public UnityEvent onPlain = new UnityEvent();
        public UnityEvent<int> onNumber = new UnityEvent<int>();
        public List<Entry> entries = new List<Entry>();
    }

    private class Receiver : MonoBehaviour
    {
        public void Add(int amount) { }
        public void Ping() { }
    }

    private readonly List<GameObject> created = new List<GameObject>();
    private Receiver receiver;

    private T Make<T>(string name) where T : Component
    {
        var go = new GameObject(name);
        created.Add(go);
        return go.AddComponent<T>();
    }

    private EGTKCalledBy.Row SingleRow()
    {
        // Wiring events from a test raises no editor change event, so ask for a fresh scan.
        EGTKEventScanner.MarkStale();
        List<EGTKCalledBy.Row> rows = EGTKCalledBy.BuildRows(receiver);
        Assert.AreEqual(1, rows.Count);
        return rows[0];
    }

    [SetUp]
    public void SetUp() => receiver = Make<Receiver>("Score");

    [TearDown]
    public void TearDown()
    {
        foreach (GameObject go in created) Object.DestroyImmediate(go);
        created.Clear();
        EGTKEventScanner.MarkStale();
    }

    [Test]
    public void ShowsCallerEventFunctionAndArgument()
    {
        Caller coin = Make<Caller>("Coin");
        UnityEventTools.AddIntPersistentListener(coin.onPlain, receiver.Add, 5);

        EGTKCalledBy.Row row = SingleRow();
        Assert.AreEqual("Coin", row.Title);
        Assert.AreEqual("On Plain → Add(5)", row.Detail);
        Assert.AreEqual(EGTKCalledBy.Status.None, row.Status);
    }

    [Test]
    public void FindsEventsInsideLists()
    {
        Caller dialogue = Make<Caller>("Dialogue");
        dialogue.entries.Add(new Caller.Entry());
        dialogue.entries.Add(new Caller.Entry());
        UnityEventTools.AddVoidPersistentListener(dialogue.entries[1].onChosen, receiver.Ping);

        Assert.AreEqual("Entries [1] › On Chosen → Ping()", SingleRow().Detail);
    }

    [Test]
    public void DynamicArgumentIsDescribed()
    {
        Caller dial = Make<Caller>("Dial");
        UnityEventTools.AddPersistentListener(dial.onNumber, receiver.Add);

        EGTKCalledBy.Row row = SingleRow();
        Assert.AreEqual("On Number → Add(value from event)", row.Detail);
        Assert.AreEqual(EGTKCalledBy.Status.None, row.Status);
    }

    [Test]
    public void IdenticalCallersShareOneRow()
    {
        foreach (string name in new[] { "Coin", "Coin (1)", "Coin (2)" })
            UnityEventTools.AddIntPersistentListener(Make<Caller>(name).onPlain, receiver.Add, 1);

        EGTKCalledBy.Row row = SingleRow();
        Assert.AreEqual("Coin × 3 objects", row.Title);
        Assert.AreEqual(3, row.Objects.Length);
    }

    [Test]
    public void InactiveCallerIsIncludedWithAWarning()
    {
        Caller coin = Make<Caller>("Coin");
        UnityEventTools.AddVoidPersistentListener(coin.onPlain, receiver.Ping);
        coin.gameObject.SetActive(false);

        EGTKCalledBy.Row row = SingleRow();
        Assert.AreEqual(EGTKCalledBy.Status.Warning, row.Status);
        Assert.AreEqual("Caller is inactive", row.StatusText);
    }

    [Test]
    public void MissingFunctionIsBroken()
    {
        Caller coin = Make<Caller>("Coin");
        UnityEventTools.AddVoidPersistentListener(coin.onPlain, receiver.Ping);

        var serialized = new UnityEditor.SerializedObject(coin);
        serialized.FindProperty("onPlain.m_PersistentCalls.m_Calls.Array.data[0].m_MethodName").stringValue = "Renamed";
        serialized.ApplyModifiedPropertiesWithoutUndo();

        Assert.AreEqual(EGTKCalledBy.Status.Broken, SingleRow().Status);
    }

    [Test]
    public void TrackerNoticesEventsFiring()
    {
        Caller dial = Make<Caller>("Dial");
        UnityEventTools.AddPersistentListener(dial.onNumber, receiver.Add);
        EGTKEventScanner.MarkStale();

        try
        {
            EGTKEventFireTracker.Track(EGTKEventScanner.GetCallsTo(receiver));
            Assert.IsNull(EGTKEventFireTracker.SecondsSinceFired(dial.onNumber));
            dial.onNumber.Invoke(3);
            Assert.IsNotNull(EGTKEventFireTracker.SecondsSinceFired(dial.onNumber));
        }
        finally
        {
            EGTKEventFireTracker.Clear();
        }
    }

    [Test]
    public void EveryComponentShowsTheList()
    {
        var covered = new HashSet<string>();
        foreach (string path in Directory.GetFiles("Assets/eventGameToolKit/Editor", "*.cs", SearchOption.AllDirectories))
        {
            string source = File.ReadAllText(path);
            if (!source.Contains("EGTKCalledBy.Draw(")) continue;
            foreach (Match m in Regex.Matches(source, @"^\[CustomEditor\(typeof\((\w+)\)", RegexOptions.Multiline))
                covered.Add(m.Groups[1].Value);
        }

        string[] missing = typeof(GameHealthManager).Assembly.GetTypes()
            .Where(t => typeof(MonoBehaviour).IsAssignableFrom(t) && !t.IsAbstract && !t.IsNested)
            .Select(t => t.Name).Where(name => !covered.Contains(name)).ToArray();

        Assert.IsEmpty(missing,
            "These components do not show the \"Called by\" list. Add them to EGTKDefaultEditor, or end " +
            "their custom editor's OnInspectorGUI with EGTKCalledBy.Draw(this): " + string.Join(", ", missing));
    }
}
