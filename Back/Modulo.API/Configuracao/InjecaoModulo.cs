using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Modulo.Common.Portas;
using Modulo.Infra;
using Modulo.Service.Relatorios;
using Modulo.Service.Servicos;

namespace Modulo.API.Configuracao;

/// <summary>
/// Raiz de composição do módulo Modulo: o host chama <see cref="AddModuloAPI"/> e nada mais precisa
/// saber das peças internas (DbContext, repositórios, serviços, controllers).
/// </summary>
public static class InjecaoModulo
{
    public const string NomeConexao = "DefaultConnection";

    public static IServiceCollection AddModuloAPI(this IServiceCollection pServicos, IConfiguration pConfiguracao)
    {
        var conexao = pConfiguracao.GetConnectionString(NomeConexao);
        if (string.IsNullOrWhiteSpace(conexao))
            throw new InvalidOperationException(
                $"A string de conexão '{NomeConexao}' do MySQL está vazia. Em desenvolvimento ela vem do " +
                "appsettings.Development.json (confira ASPNETCORE_ENVIRONMENT=Development); nos demais ambientes, " +
                $"defina a variável ConnectionStrings__{NomeConexao} ou use dotnet user-secrets.");

        pServicos.AddHttpContextAccessor();
        pServicos.AddScoped<IUsuarioAtual, UsuarioAtualHTTP>();

        // Infra: DbContext e repositórios.
        pServicos.AddModuloInfra(conexao);

        // Service: regra de negócio, um por linha.
        pServicos.AddScoped<ServicoExemplo>();
        pServicos.AddScoped<ServicoRelatorioExemplos>();
        pServicos.TryAddSingleton(TimeProvider.System);

        pServicos.AddControllers().AddApplicationPart(typeof(InjecaoModulo).Assembly);
        return pServicos;
    }
}
