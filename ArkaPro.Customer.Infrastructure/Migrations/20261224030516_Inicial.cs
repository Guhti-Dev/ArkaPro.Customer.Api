using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArkaPro.Customer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CONTATO",
                columns: table => new
                {
                    CD_CONTATO = table.Column<Guid>(type: "uuid", nullable: false),
                    TIPO = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DSC_CONTATO = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    PRINCIPAL = table.Column<bool>(type: "boolean", nullable: false),
                    DT_CRIACAO = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DT_ATUALIZACAO = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CONTATO", x => x.CD_CONTATO);
                });

            migrationBuilder.CreateTable(
                name: "DOCUMENTO",
                columns: table => new
                {
                    CD_DOCUMENTO = table.Column<Guid>(type: "uuid", nullable: false),
                    TIPO = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NUMERO = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    PRINCIPAL = table.Column<bool>(type: "boolean", nullable: false),
                    DT_CRIACAO = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DT_ATUALIZACAO = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DOCUMENTO", x => x.CD_DOCUMENTO);
                });

            migrationBuilder.CreateTable(
                name: "ENDERECO",
                columns: table => new
                {
                    CD_ENDERECO = table.Column<Guid>(type: "uuid", nullable: false),
                    CEP = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    LOGRADOURO = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    NUMERO = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    COMPLEMENTO = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    BAIRRO = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CIDADE = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    UF = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PAIS = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DT_CRIACAO = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DT_ATUALIZACAO = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ENDERECO", x => x.CD_ENDERECO);
                });

            migrationBuilder.CreateTable(
                name: "IMPORTACAO",
                columns: table => new
                {
                    NOME = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DT_IMPORTACAO = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CONTAGENS = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IMPORTACAO", x => x.NOME);
                });

            migrationBuilder.CreateTable(
                name: "PESSOA",
                columns: table => new
                {
                    CD_PESSOA = table.Column<Guid>(type: "uuid", nullable: false),
                    NOME = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    STATUS = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    URL_FOTO = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DT_CRIACAO = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CD_USUARIO_CRIACAO = table.Column<Guid>(type: "uuid", nullable: true),
                    DT_ATUALIZACAO = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CD_USUARIO_ATUALIZACAO = table.Column<Guid>(type: "uuid", nullable: true),
                    DT_EXCLUSAO = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CD_USUARIO_EXCLUSAO = table.Column<Guid>(type: "uuid", nullable: true),
                    EXCLUIDO = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PESSOA", x => x.CD_PESSOA);
                });

            migrationBuilder.CreateTable(
                name: "CLIENTE",
                columns: table => new
                {
                    CD_CLIENTE = table.Column<Guid>(type: "uuid", nullable: false),
                    CD_PESSOA = table.Column<Guid>(type: "uuid", nullable: false),
                    CD_EMPRESA = table.Column<Guid>(type: "uuid", nullable: false),
                    STATUS = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ATIVO = table.Column<bool>(type: "boolean", nullable: false),
                    DT_CRIACAO = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CD_USUARIO_CRIACAO = table.Column<Guid>(type: "uuid", nullable: true),
                    DT_ATUALIZACAO = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CD_USUARIO_ATUALIZACAO = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CLIENTE", x => x.CD_CLIENTE);
                    table.ForeignKey(
                        name: "FK_CLIENTE_CD_PESSOA",
                        column: x => x.CD_PESSOA,
                        principalTable: "PESSOA",
                        principalColumn: "CD_PESSOA",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PESSOA_CONTATO",
                columns: table => new
                {
                    CD_PESSOA = table.Column<Guid>(type: "uuid", nullable: false),
                    CD_CONTATO = table.Column<Guid>(type: "uuid", nullable: false),
                    DT_CRIACAO = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PESSOA_CONTATO", x => new { x.CD_PESSOA, x.CD_CONTATO });
                    table.ForeignKey(
                        name: "FK_PESSOA_CONTATO_CD_CONTATO",
                        column: x => x.CD_CONTATO,
                        principalTable: "CONTATO",
                        principalColumn: "CD_CONTATO",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PESSOA_CONTATO_CD_PESSOA",
                        column: x => x.CD_PESSOA,
                        principalTable: "PESSOA",
                        principalColumn: "CD_PESSOA",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PESSOA_DOCUMENTO",
                columns: table => new
                {
                    CD_PESSOA = table.Column<Guid>(type: "uuid", nullable: false),
                    CD_DOCUMENTO = table.Column<Guid>(type: "uuid", nullable: false),
                    DT_CRIACAO = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PESSOA_DOCUMENTO", x => new { x.CD_PESSOA, x.CD_DOCUMENTO });
                    table.ForeignKey(
                        name: "FK_PESSOA_DOCUMENTO_CD_DOCUMENTO",
                        column: x => x.CD_DOCUMENTO,
                        principalTable: "DOCUMENTO",
                        principalColumn: "CD_DOCUMENTO",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PESSOA_DOCUMENTO_CD_PESSOA",
                        column: x => x.CD_PESSOA,
                        principalTable: "PESSOA",
                        principalColumn: "CD_PESSOA",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PESSOA_ENDERECO",
                columns: table => new
                {
                    CD_PESSOA = table.Column<Guid>(type: "uuid", nullable: false),
                    CD_ENDERECO = table.Column<Guid>(type: "uuid", nullable: false),
                    DT_CRIACAO = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PESSOA_ENDERECO", x => new { x.CD_PESSOA, x.CD_ENDERECO });
                    table.ForeignKey(
                        name: "FK_PESSOA_ENDERECO_CD_ENDERECO",
                        column: x => x.CD_ENDERECO,
                        principalTable: "ENDERECO",
                        principalColumn: "CD_ENDERECO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PESSOA_ENDERECO_CD_PESSOA",
                        column: x => x.CD_PESSOA,
                        principalTable: "PESSOA",
                        principalColumn: "CD_PESSOA",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "USUARIO",
                columns: table => new
                {
                    CD_USUARIO = table.Column<Guid>(type: "uuid", nullable: false),
                    CD_PESSOA = table.Column<Guid>(type: "uuid", nullable: false),
                    ATIVO = table.Column<bool>(type: "boolean", nullable: false),
                    DT_CRIACAO = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CD_USUARIO_CRIACAO = table.Column<Guid>(type: "uuid", nullable: true),
                    DT_ATUALIZACAO = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CD_USUARIO_ATUALIZACAO = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USUARIO", x => x.CD_USUARIO);
                    table.ForeignKey(
                        name: "FK_USUARIO_CD_PESSOA",
                        column: x => x.CD_PESSOA,
                        principalTable: "PESSOA",
                        principalColumn: "CD_PESSOA",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CLIENTE_UNIDADE_OPERACIONAL",
                columns: table => new
                {
                    CD_CLIENTE = table.Column<Guid>(type: "uuid", nullable: false),
                    CD_UNIDADE_OPERACIONAL = table.Column<Guid>(type: "uuid", nullable: false),
                    DT_CRIACAO = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CD_USUARIO_CRIACAO = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CLIENTE_UNIDADE_OPERACIONAL", x => new { x.CD_CLIENTE, x.CD_UNIDADE_OPERACIONAL });
                    table.ForeignKey(
                        name: "FK_CLIENTE_UNIDADE_OPERACIONAL_CD_CLIENTE",
                        column: x => x.CD_CLIENTE,
                        principalTable: "CLIENTE",
                        principalColumn: "CD_CLIENTE",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CLIENTE_CD_EMPRESA",
                table: "CLIENTE",
                column: "CD_EMPRESA");

            migrationBuilder.CreateIndex(
                name: "IX_CLIENTE_CD_PESSOA",
                table: "CLIENTE",
                column: "CD_PESSOA");

            migrationBuilder.CreateIndex(
                name: "IX_CLIENTE_UNIDADE_OPERACIONAL_CD_UNIDADE_OPERACIONAL",
                table: "CLIENTE_UNIDADE_OPERACIONAL",
                column: "CD_UNIDADE_OPERACIONAL");

            migrationBuilder.CreateIndex(
                name: "UK_CLIENTE_UNIDADE_OPERACIONAL",
                table: "CLIENTE_UNIDADE_OPERACIONAL",
                columns: new[] { "CD_CLIENTE", "CD_UNIDADE_OPERACIONAL" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PESSOA_CONTATO_CD_CONTATO",
                table: "PESSOA_CONTATO",
                column: "CD_CONTATO");

            migrationBuilder.CreateIndex(
                name: "IX_PESSOA_DOCUMENTO_CD_DOCUMENTO",
                table: "PESSOA_DOCUMENTO",
                column: "CD_DOCUMENTO");

            migrationBuilder.CreateIndex(
                name: "IX_PESSOA_ENDERECO_CD_ENDERECO",
                table: "PESSOA_ENDERECO",
                column: "CD_ENDERECO");

            migrationBuilder.CreateIndex(
                name: "IX_USUARIO_CD_PESSOA",
                table: "USUARIO",
                column: "CD_PESSOA",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CLIENTE_UNIDADE_OPERACIONAL");

            migrationBuilder.DropTable(
                name: "IMPORTACAO");

            migrationBuilder.DropTable(
                name: "PESSOA_CONTATO");

            migrationBuilder.DropTable(
                name: "PESSOA_DOCUMENTO");

            migrationBuilder.DropTable(
                name: "PESSOA_ENDERECO");

            migrationBuilder.DropTable(
                name: "USUARIO");

            migrationBuilder.DropTable(
                name: "CLIENTE");

            migrationBuilder.DropTable(
                name: "CONTATO");

            migrationBuilder.DropTable(
                name: "DOCUMENTO");

            migrationBuilder.DropTable(
                name: "ENDERECO");

            migrationBuilder.DropTable(
                name: "PESSOA");
        }
    }
}
