using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dashboard.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class add_Attachment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContractorDuty_DutyResponsibilities_DutyResponsibilityId",
                table: "ContractorDuty");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractorDuty_DutyTypes_DutyTypeId",
                table: "ContractorDuty");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractorDuty_MainContracts_MainContractId",
                table: "ContractorDuty");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractorDuty_Units_UnitId",
                table: "ContractorDuty");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ContractorDuty",
                table: "ContractorDuty");

            migrationBuilder.RenameTable(
                name: "ContractorDuty",
                newName: "ContractorDuties");

            migrationBuilder.RenameIndex(
                name: "IX_ContractorDuty_UnitId",
                table: "ContractorDuties",
                newName: "IX_ContractorDuties_UnitId");

            migrationBuilder.RenameIndex(
                name: "IX_ContractorDuty_MainContractId",
                table: "ContractorDuties",
                newName: "IX_ContractorDuties_MainContractId");

            migrationBuilder.RenameIndex(
                name: "IX_ContractorDuty_DutyTypeId",
                table: "ContractorDuties",
                newName: "IX_ContractorDuties_DutyTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_ContractorDuty_DutyResponsibilityId",
                table: "ContractorDuties",
                newName: "IX_ContractorDuties_DutyResponsibilityId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ContractorDuties",
                table: "ContractorDuties",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Attachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AgreementId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attachments_Agreements_AgreementId",
                        column: x => x.AgreementId,
                        principalTable: "Agreements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_AgreementId",
                table: "Attachments",
                column: "AgreementId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContractorDuties_DutyResponsibilities_DutyResponsibilityId",
                table: "ContractorDuties",
                column: "DutyResponsibilityId",
                principalTable: "DutyResponsibilities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractorDuties_DutyTypes_DutyTypeId",
                table: "ContractorDuties",
                column: "DutyTypeId",
                principalTable: "DutyTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractorDuties_MainContracts_MainContractId",
                table: "ContractorDuties",
                column: "MainContractId",
                principalTable: "MainContracts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractorDuties_Units_UnitId",
                table: "ContractorDuties",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContractorDuties_DutyResponsibilities_DutyResponsibilityId",
                table: "ContractorDuties");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractorDuties_DutyTypes_DutyTypeId",
                table: "ContractorDuties");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractorDuties_MainContracts_MainContractId",
                table: "ContractorDuties");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractorDuties_Units_UnitId",
                table: "ContractorDuties");

            migrationBuilder.DropTable(
                name: "Attachments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ContractorDuties",
                table: "ContractorDuties");

            migrationBuilder.RenameTable(
                name: "ContractorDuties",
                newName: "ContractorDuty");

            migrationBuilder.RenameIndex(
                name: "IX_ContractorDuties_UnitId",
                table: "ContractorDuty",
                newName: "IX_ContractorDuty_UnitId");

            migrationBuilder.RenameIndex(
                name: "IX_ContractorDuties_MainContractId",
                table: "ContractorDuty",
                newName: "IX_ContractorDuty_MainContractId");

            migrationBuilder.RenameIndex(
                name: "IX_ContractorDuties_DutyTypeId",
                table: "ContractorDuty",
                newName: "IX_ContractorDuty_DutyTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_ContractorDuties_DutyResponsibilityId",
                table: "ContractorDuty",
                newName: "IX_ContractorDuty_DutyResponsibilityId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ContractorDuty",
                table: "ContractorDuty",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContractorDuty_DutyResponsibilities_DutyResponsibilityId",
                table: "ContractorDuty",
                column: "DutyResponsibilityId",
                principalTable: "DutyResponsibilities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractorDuty_DutyTypes_DutyTypeId",
                table: "ContractorDuty",
                column: "DutyTypeId",
                principalTable: "DutyTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractorDuty_MainContracts_MainContractId",
                table: "ContractorDuty",
                column: "MainContractId",
                principalTable: "MainContracts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractorDuty_Units_UnitId",
                table: "ContractorDuty",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
