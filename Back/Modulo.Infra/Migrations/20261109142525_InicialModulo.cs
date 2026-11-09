using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Modulo.Infra.Migrations
{
    /// <inheritdoc />
    public partial class InicialModulo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MODxSituacao",
                columns: table => new
                {
                    MODxSituacaoID = table.Column<short>(type: "smallint", nullable: false),
                    Valor = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MODxSituacao", x => x.MODxSituacaoID);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MODxExemplo",
                columns: table => new
                {
                    MODxExemploID = table.Column<Guid>(type: "char(36)", nullable: false),
                    Nome = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                    Preco = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MODxSituacaoID = table.Column<short>(type: "smallint", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DataAlteracao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UsuarioCriacaoID = table.Column<Guid>(type: "char(36)", nullable: false),
                    UsuarioAlteracaoID = table.Column<Guid>(type: "char(36)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MODxExemplo", x => x.MODxExemploID);
                    table.ForeignKey(
                        name: "FK_MODxExemplo_MODxSituacao_MODxSituacaoID",
                        column: x => x.MODxSituacaoID,
                        principalTable: "MODxSituacao",
                        principalColumn: "MODxSituacaoID",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.InsertData(
                table: "MODxSituacao",
                columns: new[] { "MODxSituacaoID", "Valor" },
                values: new object[,]
                {
                    { (short)1, "Ativo" },
                    { (short)2, "Inativo" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MODxExemplo_MODxSituacaoID",
                table: "MODxExemplo",
                column: "MODxSituacaoID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MODxExemplo");

            migrationBuilder.DropTable(
                name: "MODxSituacao");
        }
    }
}
