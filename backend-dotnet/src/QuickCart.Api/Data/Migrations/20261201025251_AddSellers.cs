using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuickCart.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSellers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "seller_id",
                table: "products",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "seller_id",
                table: "order_items",
                type: "uuid",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("0a3f5b1f-641b-573c-8fca-688d1cbd2312"),
                column: "seller_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("0b94855c-1857-554e-b963-bac73bdf3b63"),
                column: "seller_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("187e1af2-14aa-50fb-8d6f-b2884512ad55"),
                column: "seller_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("2d8608ad-d93b-5fa0-964e-e54050aec96a"),
                column: "seller_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("3f6c1a52-8b1e-4d6a-9c2f-1a7e5b9d0c11"),
                column: "seller_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("43f724d6-6313-52a5-9e9a-d24b444e12ee"),
                column: "seller_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("52cd3423-9ab2-54a5-9734-5b676940830b"),
                column: "seller_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("6eeb1b20-59b1-5477-b0ef-8e1ec70ac637"),
                column: "seller_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("8d2e4b71-0c3f-4e9a-b5d6-2f8a1c7e3b22"),
                column: "seller_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "products",
                keyColumn: "id",
                keyValue: new Guid("8de13a7f-1cac-59d9-9b54-4a8124ca6ce3"),
                column: "seller_id",
                value: null);

            migrationBuilder.CreateIndex(
                name: "ix_products_seller_id_created_at",
                table: "products",
                columns: new[] { "seller_id", "created_at" });

            migrationBuilder.AddCheckConstraint(
                name: "ck_products_images",
                table: "products",
                sql: "cardinality(images) BETWEEN 1 AND 4");

            migrationBuilder.AddCheckConstraint(
                name: "ck_products_prices",
                table: "products",
                sql: "price >= 0 AND offer_price >= 0 AND offer_price <= price");

            migrationBuilder.CreateIndex(
                name: "ix_order_items_seller_id",
                table: "order_items",
                column: "seller_id");

            migrationBuilder.AddForeignKey(
                name: "fk_products_users_seller_id",
                table: "products",
                column: "seller_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_products_users_seller_id",
                table: "products");

            migrationBuilder.DropIndex(
                name: "ix_products_seller_id_created_at",
                table: "products");

            migrationBuilder.DropCheckConstraint(
                name: "ck_products_images",
                table: "products");

            migrationBuilder.DropCheckConstraint(
                name: "ck_products_prices",
                table: "products");

            migrationBuilder.DropIndex(
                name: "ix_order_items_seller_id",
                table: "order_items");

            migrationBuilder.DropColumn(
                name: "seller_id",
                table: "products");

            migrationBuilder.DropColumn(
                name: "seller_id",
                table: "order_items");
        }
    }
}
