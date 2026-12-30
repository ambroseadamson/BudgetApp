using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BudgetMgrWebService.Migrations
{
    /// <inheritdoc />
    public partial class initcreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Transaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateStamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transaction", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransGroupType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransGroupType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransName",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransName", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransGroupReference",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransGroupTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransGroupReference", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransGroupReference_TransGroupType_TransGroupTypeId",
                        column: x => x.TransGroupTypeId,
                        principalTable: "TransGroupType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TransNameReference",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransGroupTypeId = table.Column<int>(type: "int", nullable: false),
                    TransNameId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransNameReference", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransNameReference_TransGroupType_TransGroupTypeId",
                        column: x => x.TransGroupTypeId,
                        principalTable: "TransGroupType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TransNameReference_TransName_TransNameId",
                        column: x => x.TransNameId,
                        principalTable: "TransName",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CreditTypeReference",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreditTypeReference", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CreditTypeReference_TransType_TransTypeId",
                        column: x => x.TransTypeId,
                        principalTable: "TransType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DebitTypeReference",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DebitTypeReference", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DebitTypeReference_TransType_TransTypeId",
                        column: x => x.TransTypeId,
                        principalTable: "TransType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CreditTypeReference_TransTypeId",
                table: "CreditTypeReference",
                column: "TransTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DebitTypeReference_TransTypeId",
                table: "DebitTypeReference",
                column: "TransTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_TransGroupReference_TransGroupTypeId",
                table: "TransGroupReference",
                column: "TransGroupTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_TransNameReference_TransGroupTypeId",
                table: "TransNameReference",
                column: "TransGroupTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_TransNameReference_TransNameId",
                table: "TransNameReference",
                column: "TransNameId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CreditTypeReference");

            migrationBuilder.DropTable(
                name: "DebitTypeReference");

            migrationBuilder.DropTable(
                name: "Transaction");

            migrationBuilder.DropTable(
                name: "TransGroupReference");

            migrationBuilder.DropTable(
                name: "TransNameReference");

            migrationBuilder.DropTable(
                name: "TransType");

            migrationBuilder.DropTable(
                name: "TransGroupType");

            migrationBuilder.DropTable(
                name: "TransName");
        }
    }
}
