using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Remembers when each event in the scene last fired during Play mode.
///
/// It adds its own listener to every event the scanner finds. These listeners exist only in
/// memory: they are never saved and are removed when Play mode ends.
/// </summary>
[InitializeOnLoad]
public static class EGTKEventFireTracker
{
    private static readonly Dictionary<UnityEventBase, Listener> Listeners = new Dictionary<UnityEventBase, Listener>();

    static EGTKEventFireTracker()
    {
        EGTKEventScanner.Scanned += calls =>
        {
            if (Application.isPlaying) Track(calls);
        };
        EditorApplication.playModeStateChanged += state =>
        {
            // Scan at the start of play so events are followed before anything is selected.
            if (state == PlayModeStateChange.EnteredPlayMode && EGTKCalledBy.IsExpanded) EGTKEventScanner.GetAllCalls();
            if (state == PlayModeStateChange.ExitingPlayMode) Clear();
        };
    }

    /// <summary>
    /// Seconds since the event last fired, or null if it has not been seen firing.
    /// </summary>
    public static double? SecondsSinceFired(UnityEventBase unityEvent)
    {
        if (!Listeners.TryGetValue(unityEvent, out Listener listener) || listener.LastFired < 0) return null;
        return Time.unscaledTimeAsDouble - listener.LastFired;
    }

    /// <summary>Starts following the events in these calls and stops following all others.</summary>
    public static void Track(IReadOnlyList<EGTKEventCall> calls)
    {
        var current = new HashSet<UnityEventBase>(calls.Select(c => c.Event));

        // Forget events on destroyed objects, or spawners would grow this list forever.
        foreach (UnityEventBase gone in Listeners.Keys.Where(e => !current.Contains(e)).ToList())
        {
            Listeners[gone].Detach();
            Listeners.Remove(gone);
        }

        foreach (UnityEventBase unityEvent in current)
            if (!Listeners.ContainsKey(unityEvent)) Listeners[unityEvent] = new Listener(unityEvent);
    }

    /// <summary>Stops following every event.</summary>
    public static void Clear()
    {
        foreach (Listener listener in Listeners.Values) listener.Detach();
        Listeners.Clear();
    }

    private sealed class Listener
    {
        public double LastFired = -1;

        private readonly UnityEventBase unityEvent;
        private readonly Delegate handler;
        private readonly MethodInfo removeMethod;

        public Listener(UnityEventBase unityEvent)
        {
            this.unityEvent = unityEvent;

            // A UnityEvent<int> only accepts a listener taking an int, so build a matching one.
            Type[] types = EGTKEventScanner.GetArgumentTypes(unityEvent);
            MethodInfo method = typeof(Listener)
                .GetMethods(BindingFlags.Instance | BindingFlags.NonPublic)
                .FirstOrDefault(m => m.Name == nameof(OnFired) && m.GetParameters().Length == types.Length);
            if (method == null) return;
            if (types.Length > 0) method = method.MakeGenericMethod(types);

            Type eventType = unityEvent.GetType();
            while (eventType.BaseType != typeof(UnityEventBase)) eventType = eventType.BaseType;

            MethodInfo addMethod = eventType.GetMethod("AddListener");
            removeMethod = eventType.GetMethod("RemoveListener");
            handler = Delegate.CreateDelegate(addMethod.GetParameters()[0].ParameterType, this, method);
            addMethod.Invoke(unityEvent, new object[] { handler });
        }

        public void Detach()
        {
            if (handler != null) removeMethod.Invoke(unityEvent, new object[] { handler });
        }

        private void OnFired() => LastFired = Time.unscaledTimeAsDouble;
        private void OnFired<T0>(T0 a) => OnFired();
        private void OnFired<T0, T1>(T0 a, T1 b) => OnFired();
        private void OnFired<T0, T1, T2>(T0 a, T1 b, T2 c) => OnFired();
        private void OnFired<T0, T1, T2, T3>(T0 a, T1 b, T2 c, T3 d) => OnFired();
    }
}
