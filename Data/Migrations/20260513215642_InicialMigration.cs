using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class InicialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Campeonatos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Descricao = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    IdExterno = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    UrlFoto = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Ativo = table.Column<bool>(type: "boolean", nullable: false),
                    DataDeCadastro = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DataDeAtualizacao = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Campeonatos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Times",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nome = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    UrlEscudo = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    IdExterno = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    DataDeCadastro = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DataDeAtualizacao = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Times", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Temporadas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CampeonatoId = table.Column<Guid>(type: "uuid", nullable: false),
                    Descricao = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Atual = table.Column<bool>(type: "boolean", nullable: false),
                    AnoInicio = table.Column<short>(type: "smallint", nullable: false),
                    AnoFim = table.Column<short>(type: "smallint", nullable: true),
                    DataDeCadastro = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DataDeAtualizacao = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Temporadas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Temporadas_Campeonatos_CampeonatoId",
                        column: x => x.CampeonatoId,
                        principalTable: "Campeonatos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Jogos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IdExterno = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Rodada = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Numero = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Local = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    GolsMandantes = table.Column<int>(type: "integer", nullable: true),
                    GolsVisitantes = table.Column<int>(type: "integer", nullable: true),
                    Data = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    TemporadaId = table.Column<Guid>(type: "uuid", nullable: false),
                    MandanteId = table.Column<Guid>(type: "uuid", nullable: false),
                    VisitanteId = table.Column<Guid>(type: "uuid", nullable: false),
                    DataDeCadastro = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DataDeAtualizacao = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jogos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Jogos_Temporadas_TemporadaId",
                        column: x => x.TemporadaId,
                        principalTable: "Temporadas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Jogos_Times_MandanteId",
                        column: x => x.MandanteId,
                        principalTable: "Times",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Jogos_Times_VisitanteId",
                        column: x => x.VisitanteId,
                        principalTable: "Times",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Campeonatos",
                columns: new[] { "Id", "Ativo", "DataDeAtualizacao", "DataDeCadastro", "Descricao", "IdExterno", "UrlFoto" },
                values: new object[,]
                {
                    { new Guid("dad52469-fc52-45de-8184-0b0a92895572"), true, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Campeonato brasileiro", "1260611", null },
                    { new Guid("f9cc9e4e-a118-4606-a23e-a84347e85b92"), true, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Copa do brasil", "1260615", null }
                });

            migrationBuilder.InsertData(
                table: "Temporadas",
                columns: new[] { "Id", "AnoFim", "AnoInicio", "Atual", "CampeonatoId", "DataDeAtualizacao", "DataDeCadastro", "Descricao" },
                values: new object[,]
                {
                    { new Guid("2de55a83-eec9-446e-a551-9d9b6987b2d6"), null, (short)2026, true, new Guid("f9cc9e4e-a118-4606-a23e-a84347e85b92"), null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "2026" },
                    { new Guid("727a97b0-2aa4-4a51-b24c-b03f646213f8"), null, (short)2026, true, new Guid("dad52469-fc52-45de-8184-0b0a92895572"), null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "2026" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Campeonatos_Ativo",
                table: "Campeonatos",
                column: "Ativo");

            migrationBuilder.CreateIndex(
                name: "IX_Campeonatos_IdExterno",
                table: "Campeonatos",
                column: "IdExterno",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Jogos_Data",
                table: "Jogos",
                column: "Data");

            migrationBuilder.CreateIndex(
                name: "IX_Jogos_IdExterno",
                table: "Jogos",
                column: "IdExterno",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Jogos_MandanteId",
                table: "Jogos",
                column: "MandanteId");

            migrationBuilder.CreateIndex(
                name: "IX_Jogos_TemporadaId",
                table: "Jogos",
                column: "TemporadaId");

            migrationBuilder.CreateIndex(
                name: "IX_Jogos_VisitanteId",
                table: "Jogos",
                column: "VisitanteId");

            migrationBuilder.CreateIndex(
                name: "IX_Temporadas_CampeonatoId_Atual",
                table: "Temporadas",
                columns: new[] { "CampeonatoId", "Atual" },
                unique: true,
                filter: "\"Atual\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_Times_IdExterno",
                table: "Times",
                column: "IdExterno",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Jogos");

            migrationBuilder.DropTable(
                name: "Temporadas");

            migrationBuilder.DropTable(
                name: "Times");

            migrationBuilder.DropTable(
                name: "Campeonatos");
        }
    }
}
