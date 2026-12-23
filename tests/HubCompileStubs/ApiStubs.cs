using System;

namespace MelonLoader
{
    [AttributeUsage(AttributeTargets.Assembly)]
    public sealed class MelonInfoAttribute : Attribute
    {
        public MelonInfoAttribute(Type melonType, string name, string version, string author) { }
    }

    [AttributeUsage(AttributeTargets.Assembly)]
    public sealed class MelonGameAttribute : Attribute
    {
        public MelonGameAttribute(string developer, string gameName) { }
    }

    public abstract class MelonMod
    {
        public MelonLogger.Instance LoggerInstance { get; internal set; } = new("CompileShim");
        public virtual void OnInitializeMelon() { }
        public virtual void OnGUI() { }
        public virtual void OnApplicationQuit() { }
    }

    public class MelonLogger
    {
        public sealed class Instance
        {
            public Instance(string name) { }
            public void Msg(string message) { }
            public void Warning(string message) { }
        }
    }

    public static class MelonPreferences
    {
        public static MelonPreferences_Category CreateCategory(string name) => new();
        public static void Save() { }
    }

    public sealed class MelonPreferences_Category
    {
        public MelonPreferences_Entry<T> CreateEntry<T>(string name, T defaultValue) =>
            new(defaultValue);
    }

    public sealed class MelonPreferences_Entry<T>
    {
        public MelonPreferences_Entry(T value) => Value = value;
        public T Value { get; set; }
    }
}

namespace UnityEngine
{
    public static class Application
    {
        public static void OpenURL(string url) { }
    }

    public struct Rect
    {
        public Rect(float x, float y, float width, float height) { }
    }

    public sealed class GUILayoutOption { }

    public static class GUI
    {
        public delegate void WindowFunction(int id);
        public static bool Button(Rect position, string text) => false;
        public static Rect Window(int id, Rect clientRect, WindowFunction function, string text) => clientRect;
        public static void DragWindow(Rect position) { }
    }

    public static class GUILayout
    {
        public static void BeginVertical() { }
        public static void EndVertical() { }
        public static void BeginHorizontal() { }
        public static void EndHorizontal() { }
        public static void Label(string text) { }
        public static void Space(float pixels) { }
        public static bool Toggle(bool value, string text) => value;
        public static float HorizontalSlider(float value, float leftValue, float rightValue) => value;
        public static bool Button(string text, params GUILayoutOption[] options) => false;
        public static GUILayoutOption Height(float height) => new();
    }
}
