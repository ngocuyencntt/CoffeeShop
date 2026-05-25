using Microsoft.EntityFrameworkCore.Migrations;


namespace CoffeeShop.Migrations
{
    public partial class updateProductImages : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Detail", "ImageUrl", "Name" },
                values: new object[] { "Lorem ipsum dolor sit amet.", "/assets/images/jeremy-yap-jn-hagwe4yw-unsplash-815x1223.jpg", "Black Diamond Coffee" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Detail", "ImageUrl", "Name", "Price" },
                values: new object[] { "Lorem ipsum dolor sit amet.", "/assets/images/nathan-dumlao-nbjho6wmrww-unsplash-815x1223.jpg", "The Roasted Bean", 35m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Detail", "ImageUrl", "Name", "Price" },
                values: new object[] { "Lorem ipsum dolor sit amet.", "/assets/images/mohammad-amirahmadi-tk2ifgn60xo-unsplash-815x1019.jpg", "Beanery Espresso", 45m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Detail", "ImageUrl", "Name", "Price" },
                values: new object[] { "Lorem ipsum dolor sit amet.", "/assets/images/anna-bratiychuk-3w2aurzeesu-unsplash-815x1223.jpg", "Americano", 25m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Detail", "ImageUrl", "Name", "Price" },
                values: new object[] { "Lorem ipsum dolor sit amet.", "/assets/images/tetiana-shyshkina-4lqjr8gu-bg-unsplash-815x1222.jpg", "Mocha", 35m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Detail", "ImageUrl", "Name", "Price" },
                values: new object[] { "Lorem ipsum dolor sit amet.", "/assets/images/giancarlo-duarte-rthw0pwclhw-unsplash-815x543.jpg", "French Press", 55m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Detail", "ImageUrl", "Name" },
                values: new object[] { "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.", "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp", "America" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Detail", "ImageUrl", "Name", "Price" },
                values: new object[] { "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.", "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp", "Vietnam", 20m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Detail", "ImageUrl", "Name", "Price" },
                values: new object[] { "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.", "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp", "United Kingdom", 15m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Detail", "ImageUrl", "Name", "Price" },
                values: new object[] { "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.", "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp", "India", 15m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Detail", "ImageUrl", "Name", "Price" },
                values: new object[] { "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.", "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp", "Russian", 25m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Detail", "ImageUrl", "Name", "Price" },
                values: new object[] { "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.", "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp", "France", 35m });
        }
    }
}
