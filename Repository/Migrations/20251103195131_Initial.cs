using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repository.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Catalogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Catalogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Surname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Birthdate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cluster",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CanonicalItemId = table.Column<int>(type: "int", nullable: true),
                    CatalogId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cluster", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cluster_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Item",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CatalogId = table.Column<int>(type: "int", nullable: false),
                    NonCanon = table.Column<bool>(type: "bit", nullable: false),
                    InCluster = table.Column<bool>(type: "bit", nullable: false),
                    ClusterId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Item", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Item_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Item_Cluster_ClusterId",
                        column: x => x.ClusterId,
                        principalTable: "Cluster",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DeteccionResultados",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CatalogoId = table.Column<int>(type: "int", nullable: false),
                    Item1Id = table.Column<int>(type: "int", nullable: false),
                    Item2Id = table.Column<int>(type: "int", nullable: false),
                    J_Titulo = table.Column<double>(type: "float", nullable: false),
                    J_Desc = table.Column<double>(type: "float", nullable: false),
                    Marca_Eq = table.Column<int>(type: "int", nullable: false),
                    Modelo_Eq = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<double>(type: "float", nullable: false),
                    Clasificacion = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeteccionResultados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeteccionResultados_Catalogs_CatalogoId",
                        column: x => x.CatalogoId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DeteccionResultados_Item_Item1Id",
                        column: x => x.Item1Id,
                        principalTable: "Item",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DeteccionResultados_Item_Item2Id",
                        column: x => x.Item2Id,
                        principalTable: "Item",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cluster_CanonicalItemId",
                table: "Cluster",
                column: "CanonicalItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Cluster_CatalogId",
                table: "Cluster",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_DeteccionResultados_CatalogoId",
                table: "DeteccionResultados",
                column: "CatalogoId");

            migrationBuilder.CreateIndex(
                name: "IX_DeteccionResultados_Item1Id",
                table: "DeteccionResultados",
                column: "Item1Id");

            migrationBuilder.CreateIndex(
                name: "IX_DeteccionResultados_Item2Id",
                table: "DeteccionResultados",
                column: "Item2Id");

            migrationBuilder.CreateIndex(
                name: "IX_Item_CatalogId",
                table: "Item",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_Item_ClusterId",
                table: "Item",
                column: "ClusterId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cluster_Item_CanonicalItemId",
                table: "Cluster",
                column: "CanonicalItemId",
                principalTable: "Item",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cluster_Catalogs_CatalogId",
                table: "Cluster");

            migrationBuilder.DropForeignKey(
                name: "FK_Item_Catalogs_CatalogId",
                table: "Item");

            migrationBuilder.DropForeignKey(
                name: "FK_Cluster_Item_CanonicalItemId",
                table: "Cluster");

            migrationBuilder.DropTable(
                name: "DeteccionResultados");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Catalogs");

            migrationBuilder.DropTable(
                name: "Item");

            migrationBuilder.DropTable(
                name: "Cluster");
        }
    }
}
