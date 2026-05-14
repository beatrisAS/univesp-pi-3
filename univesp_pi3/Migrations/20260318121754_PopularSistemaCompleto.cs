using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace univesp_pi2.Migrations
{
    /// <inheritdoc />
    public partial class PopularSistemaCompleto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Pedidos",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "ClienteNome",
                table: "Pedidos",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Brand", "Category", "Code", "Compatibility", "Descricao", "DiscountPrice", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "Stock" },
                values: new object[,]
                {
                    { 1, "Moura", "Elétrica", "MOU-BA-004", "[]", "", 289.90m, "/images/Bateria Automotiva 60Ah.png", "Bateria Automotiva 60Ah", 350.00m, 4.7000000000000002, 167, 15 },
                    { 2, "Bosch", "Freios", "BOS-PF-001", "[]", "", 89.90m, "/images/Pastilha de Freio Dianteira.png", "Pastilha de Freio Dianteira", 120.00m, 4.5, 128, 50 },
                    { 3, "NGK", "Motor", "NGK-VI-006", "[]", "", 45.90m, "/images/Vela de Ignição Iridium.png", "Vela de Ignição Iridium", 55.00m, 4.9000000000000004, 312, 0 },
                    { 4, "TRW", "Freios", "TRW-DF-005", "[]", "", 156.90m, "/images/Disco de Freio Ventilado.png", "Disco de Freio Ventilado", 180.00m, 4.4000000000000004, 92, 10 },
                    { 5, "Mann-Filter", "Fluidos", "MAN-FO-002", "[]", "", 24.90m, "/images/Filtro de Óleo do Motor.png", "Filtro de Óleo do Motor", 32.00m, 4.7999999999999998, 254, 200 },
                    { 6, "Monroe", "Suspensão", "MON-AT-003", "[]", "", 189.90m, "/images/Amortecedor Traseiro.png", "Amortecedor Traseiro", 250.00m, 4.5999999999999996, 89, 5 },
                    { 7, "Castrol", "Fluidos", "CAS-OM-008", "[]", "", 45.90m, "/images/Óleo Motor 5W30 Sintético.png", "Óleo Motor 5W30 Sintético", 60.00m, 4.7999999999999998, 445, 150 },
                    { 8, "Gates", "Motor", "GAT-CD-010", "[]", "", 129.90m, "/images/Correia Dentada.png", "Correia Dentada", 150.00m, 4.5, 178, 30 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.UpdateData(
                table: "Pedidos",
                keyColumn: "Status",
                keyValue: null,
                column: "Status",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Pedidos",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Pedidos",
                keyColumn: "ClienteNome",
                keyValue: null,
                column: "ClienteNome",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "ClienteNome",
                table: "Pedidos",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }
    }
}
