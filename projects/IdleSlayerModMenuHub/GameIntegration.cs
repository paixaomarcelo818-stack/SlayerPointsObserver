using System.Reflection;

namespace IdleSlayerModMenuHub;

/// <summary>
/// Descoberta apenas diagnóstica. Não presume que nomes encontrados sejam APIs de ganho.
/// </summary>
public static class GameIntegration
{
    public static IReadOnlyList<string> FindCandidateMethods(string methodName)
    {
        if (string.IsNullOrWhiteSpace(methodName))
            return Array.Empty<string>();

        var matches = new List<string>();
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type[] types;
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                types = ex.Types.Where(type => type is not null).Cast<Type>().ToArray();
            }
            catch
            {
                continue;
            }

            var assemblyName = assembly.GetName();
            var assemblyLabel = $"{assemblyName.Name ?? "desconhecida"}, versão {assemblyName.Version?.ToString() ?? "desconhecida"}";
            var assemblyLocation = GetAssemblyLocation(assembly);

            foreach (var type in types)
            {
                try
                {
                    foreach (var method in type.GetMethods(
                                 BindingFlags.Public |
                                 BindingFlags.NonPublic |
                                 BindingFlags.Instance |
                                 BindingFlags.Static |
                                 BindingFlags.DeclaredOnly))
                    {
                        if (!string.Equals(method.Name, methodName, StringComparison.Ordinal))
                            continue;

                        var parameters = string.Join(", ", method.GetParameters().Select(parameter =>
                            $"{FormatType(parameter.ParameterType)} {parameter.Name ?? "arg"}"));
                        var returnType = FormatType(method.ReturnType);
                        var kind = method.IsStatic ? "static" : "instância";
                        var typeName = type.FullName ?? type.Name;

                        matches.Add(
                            $"{assemblyLabel} | {assemblyLocation} | " +
                            $"{typeName}::{method.Name}({parameters}) -> {returnType} [{kind}]");
                    }
                }
                catch
                {
                    // Alguns tipos IL2CPP podem expor metadados incompletos.
                }
            }
        }

        return matches
            .Distinct(StringComparer.Ordinal)
            .OrderBy(match => match, StringComparer.Ordinal)
            .ToArray();
    }

    private static string FormatType(Type type) =>
        type.FullName ?? type.Name;

    private static string GetAssemblyLocation(Assembly assembly)
    {
        try
        {
            return string.IsNullOrWhiteSpace(assembly.Location)
                ? "<localização indisponível>"
                : assembly.Location;
        }
        catch
        {
            return "<localização indisponível>";
        }
    }
}
