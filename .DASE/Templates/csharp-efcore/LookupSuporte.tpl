{{ include "_Header.tpl" }}
#nullable enable

using System.ComponentModel;
using System.Reflection;

namespace {{ Model.Projects.Common }}.Lookups;

{{# SUPORTE das lookups do módulo, gerado no Common (EF Core padrão — sem framework). Substitui o
    XSigla/AsString/AsSigla da plataforma Tootega. Nasce sempre, mesmo sem lookup nenhuma: é ele que
    garante que o namespace `<Common>.Lookups` exista, porque toda entidade gerada faz `using` dele.

    Os métodos NÃO são de extensão de propósito: dois módulos com `Descricao(this Enum)` em
    namespaces importados juntos dariam chamada ambígua. O prefixo do módulo no nome da classe
    evita a colisão. #}}
/// <summary>
/// Acrônimo de um membro de lookup (FEFO, LIFO), que a <see cref="DescriptionAttribute"/> por
/// extenso não carrega. Vai para a coluna <c>Sigla</c> quando a lookup a declara.
/// </summary>
[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
public sealed class {{ Model.Prefix }}SiglaAttribute(string pSigla) : Attribute
{
    public string Sigla { get; } = pSigla;
}

/// <summary>Leitura da descrição (coluna <c>Valor</c>) e da sigla dos enums de lookup do módulo.</summary>
public static class {{ Model.Prefix }}LookupSuporte
{
    /// <summary>A <see cref="DescriptionAttribute"/> do membro; sem ela, o nome do membro.</summary>
    public static string Descricao<TEnum>(TEnum pValor) where TEnum : struct, Enum
    {
        var campo = typeof(TEnum).GetField(pValor.ToString());
        return campo?.GetCustomAttribute<DescriptionAttribute>()?.Description ?? pValor.ToString();
    }

    /// <summary>O acrônimo do membro; sem ele, string vazia (nunca null).</summary>
    public static string Sigla<TEnum>(TEnum pValor) where TEnum : struct, Enum
    {
        var campo = typeof(TEnum).GetField(pValor.ToString());
        return campo?.GetCustomAttribute<{{ Model.Prefix }}SiglaAttribute>()?.Sigla ?? string.Empty;
    }
}
