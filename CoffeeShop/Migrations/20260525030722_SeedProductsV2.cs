using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoffeeShop.Migrations
{
    /// <inheritdoc />
    public partial class SeedProductsV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Detail", "IsTrendingProduct" },
                values: new object[] { "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.", true });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Detail", "IsTrendingProduct" },
                values: new object[] { "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.", true });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Detail", "IsTrendingProduct" },
                values: new object[] { "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.", true });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Detail", "IsTrendingProduct" },
                values: new object[] { "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.", true });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Detail", "IsTrendingProduct" },
                values: new object[] { "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.", true });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Detail", "IsTrendingProduct" },
                values: new object[] { "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.", true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Detail", "IsTrendingProduct" },
                values: new object[] { "Lorem ipsum dolor sit amet.", false });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Detail", "IsTrendingProduct" },
                values: new object[] { "Lorem ipsum dolor sit amet.", false });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Detail", "IsTrendingProduct" },
                values: new object[] { "Lorem ipsum dolor sit amet.", false });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Detail", "IsTrendingProduct" },
                values: new object[] { "Lorem ipsum dolor sit amet.", false });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Detail", "IsTrendingProduct" },
                values: new object[] { "Lorem ipsum dolor sit amet.", false });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Detail", "IsTrendingProduct" },
                values: new object[] { "Lorem ipsum dolor sit amet.", false });
        }
    }
}
