using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Update12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "cities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    city = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "postalCodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false),
                    cityId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_postalCodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_postalCodes_cities_cityId",
                        column: x => x.cityId,
                        principalTable: "cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "addresses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    addressLine = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    postalCodeId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_addresses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_addresses_postalCodes_postalCodeId",
                        column: x => x.postalCodeId,
                        principalTable: "postalCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AddressSupplier",
                columns: table => new
                {
                    AddressesId = table.Column<int>(type: "integer", nullable: false),
                    SuppliersId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AddressSupplier", x => new { x.AddressesId, x.SuppliersId });
                    table.ForeignKey(
                        name: "FK_AddressSupplier_addresses_AddressesId",
                        column: x => x.AddressesId,
                        principalTable: "addresses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AddressSupplier_suppliers_SuppliersId",
                        column: x => x.SuppliersId,
                        principalTable: "suppliers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "contactPersons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    firstName = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    lastName = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    email = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    phone = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    addressId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contactPersons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_contactPersons_addresses_addressId",
                        column: x => x.addressId,
                        principalTable: "addresses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_suppliers_supplierName",
                table: "suppliers",
                column: "supplierName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ingredients_itemNumber",
                table: "ingredients",
                column: "itemNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_addresses_postalCodeId",
                table: "addresses",
                column: "postalCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_AddressSupplier_SuppliersId",
                table: "AddressSupplier",
                column: "SuppliersId");

            migrationBuilder.CreateIndex(
                name: "IX_cities_city",
                table: "cities",
                column: "city",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_contactPersons_addressId",
                table: "contactPersons",
                column: "addressId");

            migrationBuilder.CreateIndex(
                name: "IX_contactPersons_email",
                table: "contactPersons",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_postalCodes_cityId",
                table: "postalCodes",
                column: "cityId");

            migrationBuilder.CreateIndex(
                name: "IX_postalCodes_code",
                table: "postalCodes",
                column: "code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AddressSupplier");

            migrationBuilder.DropTable(
                name: "contactPersons");

            migrationBuilder.DropTable(
                name: "addresses");

            migrationBuilder.DropTable(
                name: "postalCodes");

            migrationBuilder.DropTable(
                name: "cities");

            migrationBuilder.DropIndex(
                name: "IX_suppliers_supplierName",
                table: "suppliers");

            migrationBuilder.DropIndex(
                name: "IX_ingredients_itemNumber",
                table: "ingredients");
        }
    }
}
