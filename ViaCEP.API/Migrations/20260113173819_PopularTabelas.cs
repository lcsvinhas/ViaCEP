using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ViaCEP.API.Migrations
{
    /// <inheritdoc />
    public partial class PopularTabelas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                INSERT INTO ""Enderecos"" 
                (""Cep"", ""Logradouro"", ""Complemento"", ""Unidade"", ""Bairro"", ""Localidade"", ""Uf"", ""Estado"", ""Regiao"", ""Ibge"", ""Gia"", ""Ddd"", ""Siafi"")
                VALUES 
                ('13418-900', 'Avenida Pádua Dias', '11', 'ESALQ - Escola Superior de Agricultura Luiz de Queiroz', 
                'Campus USP Luiz de Queiroz', 'Piracicaba', 'SP', 'São Paulo', 'Sudeste', 
                '3538709', '5356', '19', '6875')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DELETE FROM ""Enderecos"" WHERE ""Cep"" = '13418-900'");
        }
    }
}
