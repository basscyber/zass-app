using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zass.Infraestructura.Datos.Migraciones
{
    /// <inheritdoc />
    public partial class PreciosDeDiciembre : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "planes",
                keyColumn: "id",
                keyValue: (short)1,
                column: "descripcion",
                value: "30 días para probar la agenda en línea. Publicar tu ficha y aparecer en las búsquedas es gratis.");

            migrationBuilder.UpdateData(
                table: "planes",
                keyColumn: "id",
                keyValue: (short)2,
                column: "activo",
                value: false);

            migrationBuilder.UpdateData(
                table: "planes",
                keyColumn: "id",
                keyValue: (short)3,
                column: "precio_mensual",
                value: 3990);

            migrationBuilder.UpdateData(
                table: "planes",
                keyColumn: "id",
                keyValue: (short)4,
                columns: new[] { "descripcion", "precio_mensual" },
                values: new object[] { "Para quien vive de su trabajo: agenda en línea, estadísticas de tu ficha, fotos de tus trabajos, verificación prioritaria, hasta 15 servicios y 3 tarjetas.", 5990 });

            migrationBuilder.Sql(SqlPreciosDeDiciembre.PasarEsencialAProfesional);
            migrationBuilder.Sql(SqlPreciosDeDiciembre.ExtenderFundadores);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Vuelve el catalogo, no las suscripciones: no queda registro de quien estaba en el
            // Esencial ni de la fecha anterior de cada fundador, y no se le quitan dias a nadie.
            migrationBuilder.UpdateData(
                table: "planes",
                keyColumn: "id",
                keyValue: (short)1,
                column: "descripcion",
                value: "30 días para publicar tu perfil y aparecer en las búsquedas.");

            migrationBuilder.UpdateData(
                table: "planes",
                keyColumn: "id",
                keyValue: (short)2,
                column: "activo",
                value: true);

            migrationBuilder.UpdateData(
                table: "planes",
                keyColumn: "id",
                keyValue: (short)3,
                column: "precio_mensual",
                value: 5990);

            migrationBuilder.UpdateData(
                table: "planes",
                keyColumn: "id",
                keyValue: (short)4,
                columns: new[] { "descripcion", "precio_mensual" },
                values: new object[] { "Para quien vive de su trabajo: estadísticas de tu ficha, fotos de tus trabajos, verificación prioritaria, hasta 15 servicios y 3 tarjetas.", 12990 });
        }
    }
}
