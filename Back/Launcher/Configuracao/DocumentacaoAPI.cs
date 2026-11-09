using System.Reflection;

using Microsoft.OpenApi;

using Scalar.AspNetCore;

namespace Launcher.Configuracao;

/// <summary>
/// Documentação da API: o documento OpenAPI é gerado pelo ASP.NET Core NATIVO
/// (<c>Microsoft.AspNetCore.OpenApi</c>, em <c>/openapi/v1.json</c>) e exibido pelo Scalar
/// (<c>/scalar</c>). Não há Swashbuckle nem Swagger UI.
/// </summary>
/// <remarks>
/// Só existe com <c>DocumentacaoAPI:Habilitada = true</c> — ligada no appsettings.Development.json, desligada
/// por omissão: o mapa da API não fica exposto em produção sem decisão explícita.
/// </remarks>
public static class DocumentacaoAPI
{
    public const string ChaveHabilitada = "DocumentacaoAPI:Habilitada";

    public static IServiceCollection AddDocumentacaoAPI(this IServiceCollection pServicos)
    {
        pServicos.AddOpenApi(o => o.AddDocumentTransformer((pDocumento, _, _) =>
        {
            var versao = Assembly.GetEntryAssembly()?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
            pDocumento.Info = new OpenApiInfo
            {
                Title = "Treinamento — API",
                Version = versao ?? "dev",
                Description = "API do back-end do Treinamento. Erros de negócio voltam como ProblemDetails: " +
                              "422 com os erros por campo, 404 quando o registro não existe.",
            };
            return Task.CompletedTask;
        }));
        return pServicos;
    }

    public static WebApplication MapDocumentacaoAPI(this WebApplication pApp)
    {
        pApp.MapOpenApi();
        pApp.MapScalarApiReference(o => o
            .WithTitle("Treinamento — API")
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient));
        return pApp;
    }
}
