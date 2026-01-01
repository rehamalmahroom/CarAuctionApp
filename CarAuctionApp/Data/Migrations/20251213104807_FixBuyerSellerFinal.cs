using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarAuctionApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixBuyerSellerFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Seller",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Buyer",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Seller_UserId",
                table: "Seller",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Buyer_UserId",
                table: "Buyer",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Buyer_AspNetUsers_UserId",
                table: "Buyer",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Seller_AspNetUsers_UserId",
                table: "Seller",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Buyer_AspNetUsers_UserId",
                table: "Buyer");

            migrationBuilder.DropForeignKey(
                name: "FK_Seller_AspNetUsers_UserId",
                table: "Seller");

            migrationBuilder.DropIndex(
                name: "IX_Seller_UserId",
                table: "Seller");

            migrationBuilder.DropIndex(
                name: "IX_Buyer_UserId",
                table: "Buyer");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Seller");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Buyer");
        }
    }
}
