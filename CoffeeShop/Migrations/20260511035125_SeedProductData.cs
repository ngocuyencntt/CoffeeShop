using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoffeeShop.Migrations
{
    /// <inheritdoc />
    public partial class SeedProductData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "Detail",
                value: "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "Detail",
                value: "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "Detail",
                value: "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "Detail",
                value: "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "Detail",
                value: "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                column: "Detail",
                value: "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "Detail",
                value: "Name product");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "Detail",
                value: "Vietnamese product");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "Detail",
                value: "UK product");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "Detail",
                value: "India product");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "Detail",
                value: "Russian product");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                column: "Detail",
                value: "France product");
        }
    }
}
