using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELOHotel.Migrations
{
    /// <inheritdoc />
    public partial class AddCheckIn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CheckIns_Kamars_KamarId",
                table: "CheckIns");

            migrationBuilder.DropForeignKey(
                name: "FK_CheckIns_Tamu_TamuId",
                table: "CheckIns");

            migrationBuilder.DropIndex(
                name: "IX_CheckIns_KamarId",
                table: "CheckIns");

            migrationBuilder.DropIndex(
                name: "IX_CheckIns_TamuId",
                table: "CheckIns");

            migrationBuilder.DropColumn(
                name: "KamarId",
                table: "CheckIns");

            migrationBuilder.DropColumn(
                name: "TanggalCheckOut",
                table: "CheckIns");

            migrationBuilder.DropColumn(
                name: "TotalBayar",
                table: "CheckIns");

            migrationBuilder.RenameColumn(
                name: "TanggalCheckIn",
                table: "CheckIns",
                newName: "CheckInTime");

            migrationBuilder.RenameColumn(
                name: "TamuId",
                table: "CheckIns",
                newName: "Harga");

            migrationBuilder.AddColumn<bool>(
                name: "IsCheckedOut",
                table: "CheckIns",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "NIK",
                table: "CheckIns",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Nama",
                table: "CheckIns",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "TipeKamar",
                table: "CheckIns",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCheckedOut",
                table: "CheckIns");

            migrationBuilder.DropColumn(
                name: "NIK",
                table: "CheckIns");

            migrationBuilder.DropColumn(
                name: "Nama",
                table: "CheckIns");

            migrationBuilder.DropColumn(
                name: "TipeKamar",
                table: "CheckIns");

            migrationBuilder.RenameColumn(
                name: "Harga",
                table: "CheckIns",
                newName: "TamuId");

            migrationBuilder.RenameColumn(
                name: "CheckInTime",
                table: "CheckIns",
                newName: "TanggalCheckIn");

            migrationBuilder.AddColumn<int>(
                name: "KamarId",
                table: "CheckIns",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "TanggalCheckOut",
                table: "CheckIns",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalBayar",
                table: "CheckIns",
                type: "decimal(65,30)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CheckIns_KamarId",
                table: "CheckIns",
                column: "KamarId");

            migrationBuilder.CreateIndex(
                name: "IX_CheckIns_TamuId",
                table: "CheckIns",
                column: "TamuId");

            migrationBuilder.AddForeignKey(
                name: "FK_CheckIns_Kamars_KamarId",
                table: "CheckIns",
                column: "KamarId",
                principalTable: "Kamars",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CheckIns_Tamu_TamuId",
                table: "CheckIns",
                column: "TamuId",
                principalTable: "Tamu",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
