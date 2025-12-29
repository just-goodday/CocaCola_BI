using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CocaCola_BI_Dashboard.Migrations
{
    /// <inheritdoc />
    public partial class Inicial_ModeloEstrella : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DimCanales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreCanal = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Region = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DimCanales", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DimClientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Segmento = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NivelSocioeconomico = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DimClientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DimProductos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Categoria = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EsSaludable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DimProductos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DimProveedores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pais = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DimProveedores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DimTiempos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Anio = table.Column<int>(type: "int", nullable: false),
                    Trimestre = table.Column<int>(type: "int", nullable: false),
                    Mes = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DimTiempos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FactVentas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CantidadVendida = table.Column<int>(type: "int", nullable: false),
                    IngresoTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CostoOperativo = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    CanalId = table.Column<int>(type: "int", nullable: false),
                    ClienteId = table.Column<int>(type: "int", nullable: false),
                    ProveedorId = table.Column<int>(type: "int", nullable: false),
                    TiempoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FactVentas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FactVentas_DimCanales_CanalId",
                        column: x => x.CanalId,
                        principalTable: "DimCanales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FactVentas_DimClientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "DimClientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FactVentas_DimProductos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "DimProductos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FactVentas_DimProveedores_ProveedorId",
                        column: x => x.ProveedorId,
                        principalTable: "DimProveedores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FactVentas_DimTiempos_TiempoId",
                        column: x => x.TiempoId,
                        principalTable: "DimTiempos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FactVentas_CanalId",
                table: "FactVentas",
                column: "CanalId");

            migrationBuilder.CreateIndex(
                name: "IX_FactVentas_ClienteId",
                table: "FactVentas",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_FactVentas_ProductoId",
                table: "FactVentas",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_FactVentas_ProveedorId",
                table: "FactVentas",
                column: "ProveedorId");

            migrationBuilder.CreateIndex(
                name: "IX_FactVentas_TiempoId",
                table: "FactVentas",
                column: "TiempoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FactVentas");

            migrationBuilder.DropTable(
                name: "DimCanales");

            migrationBuilder.DropTable(
                name: "DimClientes");

            migrationBuilder.DropTable(
                name: "DimProductos");

            migrationBuilder.DropTable(
                name: "DimProveedores");

            migrationBuilder.DropTable(
                name: "DimTiempos");
        }
    }
}
