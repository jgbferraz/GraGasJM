using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GraGasJM.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddClassificacaoProduto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Classificacao",
                table: "Produtos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Produtos",
                keyColumn: "Id",
                keyValue: 1,
                column: "Classificacao",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Produtos",
                keyColumn: "Id",
                keyValue: 2,
                column: "Classificacao",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Produtos",
                keyColumn: "Id",
                keyValue: 3,
                column: "Classificacao",
                value: 5);

            migrationBuilder.Sql(
                """
                UPDATE Produtos
                SET Classificacao = 2
                WHERE Classificacao IS NULL
                  AND lower(Nome) LIKE '%vasilhame%'
                  AND lower(Nome) LIKE '%p13%';

                UPDATE Produtos
                SET Classificacao = 1
                WHERE Classificacao IS NULL
                  AND (lower(Nome) LIKE '%botij%' OR lower(Nome) LIKE '%p13%');

                UPDATE Produtos
                SET Classificacao = 4
                WHERE Classificacao IS NULL
                  AND lower(Nome) LIKE '%vasilhame%'
                  AND lower(Nome) LIKE '%água%';

                UPDATE Produtos
                SET Classificacao = 3
                WHERE Classificacao IS NULL
                  AND (lower(Nome) LIKE '%galão%' OR lower(Nome) LIKE '%galao%' OR lower(Nome) LIKE '%água%');

                UPDATE Produtos
                SET Classificacao = 6
                WHERE Classificacao IS NULL
                  AND lower(Nome) LIKE '%carvão%'
                  AND lower(Nome) LIKE '%grande%';

                UPDATE Produtos
                SET Classificacao = 5
                WHERE Classificacao IS NULL
                  AND lower(Nome) LIKE '%carvão%';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Classificacao",
                table: "Produtos");
        }
    }
}
