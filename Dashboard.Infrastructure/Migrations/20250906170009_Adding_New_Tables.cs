using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dashboard.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Adding_New_Tables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UnitName",
                table: "Units");

            migrationBuilder.CreateTable(
                name: "Constructors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Constructors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConstructorTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConstructorTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DutyResponsibilities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DutyResponsibilities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DutyTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DutyTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MainContracts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Total = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    AgreementId = table.Column<int>(type: "int", nullable: false),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    ConstructorId = table.Column<int>(type: "int", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedById = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainContracts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MainContracts_Agreements_AgreementId",
                        column: x => x.AgreementId,
                        principalTable: "Agreements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MainContracts_ConstructorTypes_TypeId",
                        column: x => x.TypeId,
                        principalTable: "ConstructorTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MainContracts_Constructors_ConstructorId",
                        column: x => x.ConstructorId,
                        principalTable: "Constructors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContractorDuty",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UnitId = table.Column<int>(type: "int", nullable: false),
                    DutyTypeId = table.Column<int>(type: "int", nullable: false),
                    DutyResponsibilityId = table.Column<int>(type: "int", nullable: false),
                    MainContractId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractorDuty", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractorDuty_DutyResponsibilities_DutyResponsibilityId",
                        column: x => x.DutyResponsibilityId,
                        principalTable: "DutyResponsibilities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContractorDuty_DutyTypes_DutyTypeId",
                        column: x => x.DutyTypeId,
                        principalTable: "DutyTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContractorDuty_MainContracts_MainContractId",
                        column: x => x.MainContractId,
                        principalTable: "MainContracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContractorDuty_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContractorDuty_DutyResponsibilityId",
                table: "ContractorDuty",
                column: "DutyResponsibilityId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractorDuty_DutyTypeId",
                table: "ContractorDuty",
                column: "DutyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractorDuty_MainContractId",
                table: "ContractorDuty",
                column: "MainContractId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractorDuty_UnitId",
                table: "ContractorDuty",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_MainContracts_AgreementId",
                table: "MainContracts",
                column: "AgreementId");

            migrationBuilder.CreateIndex(
                name: "IX_MainContracts_ConstructorId",
                table: "MainContracts",
                column: "ConstructorId");

            migrationBuilder.CreateIndex(
                name: "IX_MainContracts_TypeId",
                table: "MainContracts",
                column: "TypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContractorDuty");

            migrationBuilder.DropTable(
                name: "DutyResponsibilities");

            migrationBuilder.DropTable(
                name: "DutyTypes");

            migrationBuilder.DropTable(
                name: "MainContracts");

            migrationBuilder.DropTable(
                name: "ConstructorTypes");

            migrationBuilder.DropTable(
                name: "Constructors");

            migrationBuilder.AddColumn<string>(
                name: "UnitName",
                table: "Units",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
