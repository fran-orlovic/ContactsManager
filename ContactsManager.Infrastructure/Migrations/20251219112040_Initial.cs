using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ContactsManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    CountryID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CountryName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.CountryID);
                });

            migrationBuilder.CreateTable(
                name: "Persons",
                columns: table => new
                {
                    PersonID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PersonName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CountryID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TaxIdentificationNumber = table.Column<string>(type: "varchar(8)", nullable: true, defaultValue: "ABC12345")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Persons", x => x.PersonID);
                    table.CheckConstraint("CHK_TIN", "len([TaxIdentificationNumber]) = 8");
                    table.ForeignKey(
                        name: "FK_Persons_Countries_CountryID",
                        column: x => x.CountryID,
                        principalTable: "Countries",
                        principalColumn: "CountryID");
                });

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "CountryID", "CountryName" },
                values: new object[,]
                {
                    { new Guid("07bab6b3-fce9-42bb-86ef-a5f2ea529c50"), "Ukraine" },
                    { new Guid("3103072a-3e2c-408e-a03c-0605ec5769c0"), "Thailand" },
                    { new Guid("aa5d526e-9b91-435b-a773-676f93b6699c"), "Philipines" },
                    { new Guid("c099c734-e5ae-436c-bc76-87a7806ca97a"), "China" },
                    { new Guid("d0ec8b4c-fc38-4a03-90cb-03448fb6bb48"), "Serbia" }
                });

            migrationBuilder.InsertData(
                table: "Persons",
                columns: new[] { "PersonID", "Address", "CountryID", "DateOfBirth", "Email", "Gender", "PersonName" },
                values: new object[,]
                {
                    { new Guid("5d74a1b3-4644-45d4-b9fc-216263714261"), "484 Clarendon Court", new Guid("07bab6b3-fce9-42bb-86ef-a5f2ea529c50"), new DateTime(1997, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "lwoodwing9@wix.com", "Male", "Lombard" },
                    { new Guid("7f4ce78f-461d-47f3-af1c-6eec8f790d04"), "6 Morningstar Circle", new Guid("3103072a-3e2c-408e-a03c-0605ec5769c0"), new DateTime(1990, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "ushears1@globo.com", "Female", "Ursa" },
                    { new Guid("aa5d526e-9b91-435b-a773-676f93b6699c"), "4 Parkside Point", new Guid("c099c734-e5ae-436c-bc76-87a7806ca97a"), new DateTime(1989, 8, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "mwebsdale0@people.com.cn", "Female", "Marguerite" },
                    { new Guid("b197ae28-08f8-492f-8319-bebff2e23b21"), "97570 Raven Circle", new Guid("d0ec8b4c-fc38-4a03-90cb-03448fb6bb48"), new DateTime(1983, 2, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "mlingfoot5@netvibes.com", "Male", "Michael" },
                    { new Guid("e68b9e2b-bb12-4342-8e5e-7f4c156d1484"), "83187 Merry Drive", new Guid("c099c734-e5ae-436c-bc76-87a7806ca97a"), new DateTime(1988, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "asarvar@dropbox.com", "Female", "Angie" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Persons_CountryID",
                table: "Persons",
                column: "CountryID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Persons");

            migrationBuilder.DropTable(
                name: "Countries");
        }
    }
}
