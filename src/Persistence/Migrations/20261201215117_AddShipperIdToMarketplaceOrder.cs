using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddShipperIdToMarketplaceOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_marketplaceOrders_shippingContracts_ShippingContractId",
                table: "marketplaceOrders");

            migrationBuilder.DropIndex(
                name: "IX_marketplaceOrders_ShippingContractId",
                table: "marketplaceOrders");

            migrationBuilder.AddColumn<Guid>(
                name: "ShipperId",
                table: "marketplaceOrders",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddUniqueConstraint(
                name: "AK_shippingContracts_Id_ShipperId",
                table: "shippingContracts",
                columns: new[] { "Id", "ShipperId" });

            migrationBuilder.CreateIndex(
                name: "IX_marketplaceOrders_ShipperId",
                table: "marketplaceOrders",
                column: "ShipperId");

            migrationBuilder.CreateIndex(
                name: "IX_marketplaceOrders_ShippingContractId_ShipperId",
                table: "marketplaceOrders",
                columns: new[] { "ShippingContractId", "ShipperId" });

            migrationBuilder.AddForeignKey(
                name: "FK_marketplaceOrders_shippers_ShipperId",
                table: "marketplaceOrders",
                column: "ShipperId",
                principalTable: "shippers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_marketplaceOrders_shippingContracts_ShippingContractId_ShipperId",
                table: "marketplaceOrders",
                columns: new[] { "ShippingContractId", "ShipperId" },
                principalTable: "shippingContracts",
                principalColumns: new[] { "Id", "ShipperId" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_marketplaceOrders_shippers_ShipperId",
                table: "marketplaceOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_marketplaceOrders_shippingContracts_ShippingContractId_ShipperId",
                table: "marketplaceOrders");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_shippingContracts_Id_ShipperId",
                table: "shippingContracts");

            migrationBuilder.DropIndex(
                name: "IX_marketplaceOrders_ShipperId",
                table: "marketplaceOrders");

            migrationBuilder.DropIndex(
                name: "IX_marketplaceOrders_ShippingContractId_ShipperId",
                table: "marketplaceOrders");

            migrationBuilder.DropColumn(
                name: "ShipperId",
                table: "marketplaceOrders");

            migrationBuilder.CreateIndex(
                name: "IX_marketplaceOrders_ShippingContractId",
                table: "marketplaceOrders",
                column: "ShippingContractId");

            migrationBuilder.AddForeignKey(
                name: "FK_marketplaceOrders_shippingContracts_ShippingContractId",
                table: "marketplaceOrders",
                column: "ShippingContractId",
                principalTable: "shippingContracts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
