using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TMS_Proposal_Backend.Migrations
{
    /// <inheritdoc />
    public partial class CreateGroupRequestInformation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RequestAttachments_Requests_RequestId",
                table: "RequestAttachments");

            migrationBuilder.AlterColumn<Guid>(
                name: "RequestId",
                table: "RequestAttachments",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "GroupRequestId",
                table: "RequestAttachments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "GroupRequestInformations",
                columns: table => new
                {
                    GroupRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TransportationInfo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JobDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    JobType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupRequestInformations", x => x.GroupRequestId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RequestAttachments_GroupRequestId",
                table: "RequestAttachments",
                column: "GroupRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_RequestAttachments_GroupRequestInformations_GroupRequestId",
                table: "RequestAttachments",
                column: "GroupRequestId",
                principalTable: "GroupRequestInformations",
                principalColumn: "GroupRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_RequestAttachments_Requests_RequestId",
                table: "RequestAttachments",
                column: "RequestId",
                principalTable: "Requests",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RequestAttachments_GroupRequestInformations_GroupRequestId",
                table: "RequestAttachments");

            migrationBuilder.DropForeignKey(
                name: "FK_RequestAttachments_Requests_RequestId",
                table: "RequestAttachments");

            migrationBuilder.DropTable(
                name: "GroupRequestInformations");

            migrationBuilder.DropIndex(
                name: "IX_RequestAttachments_GroupRequestId",
                table: "RequestAttachments");

            migrationBuilder.DropColumn(
                name: "GroupRequestId",
                table: "RequestAttachments");

            migrationBuilder.AlterColumn<Guid>(
                name: "RequestId",
                table: "RequestAttachments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RequestAttachments_Requests_RequestId",
                table: "RequestAttachments",
                column: "RequestId",
                principalTable: "Requests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
