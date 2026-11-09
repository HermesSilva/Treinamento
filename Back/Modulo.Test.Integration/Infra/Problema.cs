namespace Modulo.Test.Integration.Infra;

/// <summary>Corpo de erro (ProblemDetails / ValidationProblemDetails) como o front o lê.</summary>
public sealed record Problema(string? Title, int? Status, Dictionary<string, string[]>? Errors);
