using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGroupsAttachmentsAndJsonbAttributes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_technicians_phone",
                table: "technicians");

            migrationBuilder.DropIndex(
                name: "ix_clients_phone",
                table: "clients");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "clients");

            migrationBuilder.RenameColumn(
                name: "part_name",
                table: "repair_parts",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "cost",
                table: "repair_parts",
                newName: "unit_price");

            migrationBuilder.AlterColumn<string>(
                name: "specialization",
                table: "technicians",
                type: "varchar(150)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(100)");

            migrationBuilder.AlterColumn<string>(
                name: "phone",
                table: "technicians",
                type: "varchar(30)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(20)");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "technicians",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<int>(
                name: "quantity",
                table: "repair_parts",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "part_number",
                table: "repair_parts",
                type: "varchar(100)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "attributes",
                table: "repair_orders",
                type: "jsonb",
                nullable: false,
                defaultValue: "{}");

            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "repair_orders",
                type: "varchar(500)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "title",
                table: "repair_orders",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "updated_at",
                table: "repair_orders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "phone",
                table: "clients",
                type: "varchar(30)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(20)");

            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "clients",
                type: "varchar(150)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "repair_attachments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    original_name = table.Column<string>(type: "varchar(255)", nullable: false),
                    repair_order_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_repair_attachments", x => x.id);
                    table.ForeignKey(
                        name: "fk_repair_attachments_repair_orders_repair_order_id",
                        column: x => x.repair_order_id,
                        principalTable: "repair_orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "repair_service_types",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "varchar(255)", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "timezone('utc', now())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_repair_service_types", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "repair_order_services",
                columns: table => new
                {
                    repair_order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    repair_service_type_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_repair_order_services", x => new { x.repair_order_id, x.repair_service_type_id });
                    table.ForeignKey(
                        name: "fk_repair_order_services_repair_orders_repair_order_id",
                        column: x => x.repair_order_id,
                        principalTable: "repair_orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_repair_order_services_repair_service_types_repair_service_t",
                        column: x => x.repair_service_type_id,
                        principalTable: "repair_service_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_repair_orders_title",
                table: "repair_orders",
                column: "title",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_clients_email",
                table: "clients",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_repair_attachments_repair_order_id",
                table: "repair_attachments",
                column: "repair_order_id");

            migrationBuilder.CreateIndex(
                name: "ix_repair_order_services_repair_service_type_id",
                table: "repair_order_services",
                column: "repair_service_type_id");

            migrationBuilder.CreateIndex(
                name: "ix_repair_service_types_name",
                table: "repair_service_types",
                column: "name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "repair_attachments");

            migrationBuilder.DropTable(
                name: "repair_order_services");

            migrationBuilder.DropTable(
                name: "repair_service_types");

            migrationBuilder.DropIndex(
                name: "ix_repair_orders_title",
                table: "repair_orders");

            migrationBuilder.DropIndex(
                name: "ix_clients_email",
                table: "clients");

            migrationBuilder.DropColumn(
                name: "part_number",
                table: "repair_parts");

            migrationBuilder.DropColumn(
                name: "attributes",
                table: "repair_orders");

            migrationBuilder.DropColumn(
                name: "description",
                table: "repair_orders");

            migrationBuilder.DropColumn(
                name: "title",
                table: "repair_orders");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "repair_orders");

            migrationBuilder.RenameColumn(
                name: "unit_price",
                table: "repair_parts",
                newName: "cost");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "repair_parts",
                newName: "part_name");

            migrationBuilder.AlterColumn<string>(
                name: "specialization",
                table: "technicians",
                type: "varchar(100)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(150)");

            migrationBuilder.AlterColumn<string>(
                name: "phone",
                table: "technicians",
                type: "varchar(20)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(30)");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "technicians",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<int>(
                name: "quantity",
                table: "repair_parts",
                type: "integer",
                nullable: false,
                defaultValue: 1,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "phone",
                table: "clients",
                type: "varchar(20)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(30)");

            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "clients",
                type: "varchar(100)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(150)");

            migrationBuilder.AddColumn<DateTime>(
                name: "created_at",
                table: "clients",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "timezone('utc', now())");

            migrationBuilder.CreateIndex(
                name: "ix_technicians_phone",
                table: "technicians",
                column: "phone",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_clients_phone",
                table: "clients",
                column: "phone",
                unique: true);
        }
    }
}
