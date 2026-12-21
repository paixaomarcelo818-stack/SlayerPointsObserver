using System.Reflection;

namespace IdleSlayerModMenuHub;

/// <summary>
/// Descoberta apenas diagnóstica. Não presume que nomes encontrados sejam APIs de ganho.
/// </summary>
public static class GameIntegration
{
    public static IReadOnlyList<string> FindCandidateMethods(string methodName)
    {
        var matches = new List<string>();
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type[] types;
            try { types = assembly.GetTypes(); }
            catch (ReflectionTypeLoadException ex) { types = ex.Types.Where(t => t is not null).Cast<Type>().ToArray(); }
            catch { continue; }

            foreach (var type in types)
            {
                try
                {
                    foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic |
                                 BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
                    {
                        if (string.Equals(method.Name, methodName, StringComparison.Ordinal))
                            matches.Add($"{type.FullName}::{method}");
                    }
                }
                catch { /* Assemblies IL2CPP podem expor tipos parcialmente. */ }
            }
        }
        return matches;
    }
}
