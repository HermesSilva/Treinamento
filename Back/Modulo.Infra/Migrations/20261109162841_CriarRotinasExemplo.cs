using Microsoft.EntityFrameworkCore.Migrations;

using Modulo.Infra.Persistencia.Rotinas;

#nullable disable

namespace Modulo.Infra.Migrations
{
    /// <summary>
    /// Cria as rotinas de exemplo do banco: a function <c>MODxFN_PrecoComDesconto</c> (v1) e a procedure
    /// <c>MODxSP_ListarExemplosPorSituacao</c> (v1).
    /// </summary>
    /// <remarks>
    /// Rotina de banco não aparece no modelo de tabelas do EF, então o <c>migrations add</c> gera esta migração
    /// VAZIA: o conteúdo é escrito à mão, lendo o SQL VERSIONADO de Persistencia/Rotinas. O <c>Down</c> desfaz
    /// exatamente o <c>Up</c>, para a migração poder ser revertida (<c>dotnet ef database update InicialModulo</c>).
    /// <para>
    /// O <c>DROP ... IF EXISTS</c> antes do <c>CREATE</c> torna o passo seguro de repetir numa base em que a
    /// rotina já tenha sido criada à mão.
    /// </para>
    /// </remarks>
    public partial class CriarRotinasExemplo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS MODxFN_PrecoComDesconto;");
            migrationBuilder.Sql(RotinasSQL.Ler("MODxFN_PrecoComDesconto.v1"));

            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS MODxSP_ListarExemplosPorSituacao;");
            migrationBuilder.Sql(RotinasSQL.Ler("MODxSP_ListarExemplosPorSituacao.v1"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS MODxSP_ListarExemplosPorSituacao;");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS MODxFN_PrecoComDesconto;");
        }
    }
}
