using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddAuthPasswordHashing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM Users WHERE Email = 'customer@ecommerce.local')
                    UPDATE Users SET PasswordHash = '100000.B5A7FBCF4C373F3C9BA6841197EA1ABA.2691D2CCE312F57175A39383CFE5F4F6D3F7E77CC56158DB4B9235BFE9812E17'
                    WHERE Email = 'customer@ecommerce.local';

                IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'admin@ecommerce.local')
                    INSERT INTO Users (Name, Email, PasswordHash, Role, IsActive)
                    VALUES ('Test Admin', 'admin@ecommerce.local', '100000.51D714DAD1DA299D9BF85F565FB4D803.A3D7DB4073E987A931D5E53B5F4E4D0B0E7354C658F2674C0F7412EC0066C798', 'Admin', 1);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
