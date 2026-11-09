using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Modulo.Common.Portas;
using Modulo.Infra.Persistencia;
using Modulo.Infra.Persistencia.Repositorios;

namespace Modulo.Infra;

/// <summary>
/// Composição da Infra: DbContext (MySQL) e repositórios. Os repositórios são <c>internal</c> — fora da
/// Infra só se enxerga a porta do Common.
/// </summary>
public static class InjecaoModuloInfra
{
    public static IServiceCollection AddModuloInfra(this IServiceCollection pServicos, string pConexao)
    {
        // Provedor oficial da Oracle (MySql.EntityFrameworkCore). Não precisa conectar no boot para
        // descobrir a versão do servidor: a conexão só abre na primeira consulta.
        pServicos.AddDbContext<MODxDBContext>(o => o.UseMySQL(pConexao));

        pServicos.AddScoped<IRepositorioExemplo, RepositorioExemplo>();
        return pServicos;
    }
}
