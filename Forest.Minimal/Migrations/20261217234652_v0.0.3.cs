using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Forest.Minimal.Migrations;

/// <inheritdoc />
public partial class _20261217234652_v003 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "payment_events",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                event_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                register = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_payment_events", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "payments",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                product_id = table.Column<Guid>(type: "uuid", nullable: false),
                price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                purchase_id = table.Column<Guid>(type: "uuid", nullable: false),
                provider_payment_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                register = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                enable = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_payments", x => x.id);
                table.ForeignKey(
                    name: "FK_payments_users_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "products",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                element_id = table.Column<Guid>(type: "uuid", nullable: false),
                state = table.Column<int>(type: "integer", nullable: false),
                currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                provider_product_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                provider_price_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                register = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                enable = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_products", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "purchases",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                total_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                status = table.Column<int>(type: "integer", nullable: false),
                email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: true),
                provider_session_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                provider_payment_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                provider_customer_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                paid_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                register = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                enable = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_purchases", x => x.id);
                table.ForeignKey(
                    name: "FK_purchases_users_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "products_and_purchase",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                purchase_id = table.Column<Guid>(type: "uuid", nullable: false),
                product_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_products_and_purchase", x => x.id);
                table.ForeignKey(
                    name: "FK_products_and_purchase_purchases_purchase_id",
                    column: x => x.purchase_id,
                    principalTable: "purchases",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_payment_events_event_id",
            table: "payment_events",
            column: "event_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_payment_events_register",
            table: "payment_events",
            column: "register");

        migrationBuilder.CreateIndex(
            name: "IX_payments_product_id",
            table: "payments",
            column: "product_id");

        migrationBuilder.CreateIndex(
            name: "IX_payments_provider_payment_id",
            table: "payments",
            column: "provider_payment_id");

        migrationBuilder.CreateIndex(
            name: "IX_payments_purchase_id",
            table: "payments",
            column: "purchase_id");

        migrationBuilder.CreateIndex(
            name: "IX_payments_user_id",
            table: "payments",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_products_element_id",
            table: "products",
            column: "element_id");

        migrationBuilder.CreateIndex(
            name: "IX_products_provider_price_id",
            table: "products",
            column: "provider_price_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_products_provider_product_id",
            table: "products",
            column: "provider_product_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_products_register",
            table: "products",
            column: "register");

        migrationBuilder.CreateIndex(
            name: "IX_products_and_purchase_product_id",
            table: "products_and_purchase",
            column: "product_id");

        migrationBuilder.CreateIndex(
            name: "IX_products_and_purchase_purchase_id",
            table: "products_and_purchase",
            column: "purchase_id");

        migrationBuilder.CreateIndex(
            name: "IX_products_and_purchase_purchase_id_product_id",
            table: "products_and_purchase",
            columns: new[] { "purchase_id", "product_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_purchases_provider_customer_id",
            table: "purchases",
            column: "provider_customer_id");

        migrationBuilder.CreateIndex(
            name: "IX_purchases_provider_payment_id",
            table: "purchases",
            column: "provider_payment_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_purchases_provider_session_id",
            table: "purchases",
            column: "provider_session_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_purchases_register",
            table: "purchases",
            column: "register");

        migrationBuilder.CreateIndex(
            name: "IX_purchases_user_id",
            table: "purchases",
            column: "user_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "payment_events");

        migrationBuilder.DropTable(
            name: "payments");

        migrationBuilder.DropTable(
            name: "products");

        migrationBuilder.DropTable(
            name: "products_and_purchase");

        migrationBuilder.DropTable(
            name: "purchases");
    }
}
