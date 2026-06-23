using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace leapcert_back.Migrations
{
    public partial class InitialBaseSchema : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tb_genero",
                columns: table => new
                {
                    codigo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nome = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_tb_genero", x => x.codigo));

            migrationBuilder.CreateTable(
                name: "tb_modulos",
                columns: table => new
                {
                    codigo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    rota = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    icone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    hasChildren = table.Column<bool>(type: "bit", nullable: false),
                    childoff = table.Column<int>(type: "int", nullable: true),
                    ordem = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_tb_modulos", x => x.codigo));

            migrationBuilder.CreateTable(
                name: "tb_perfil",
                columns: table => new
                {
                    codigo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nome = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_tb_perfil", x => x.codigo));

            migrationBuilder.CreateTable(
                name: "tb_permissoes_modulo",
                columns: table => new
                {
                    codigo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    fk_modulo = table.Column<int>(type: "int", nullable: false),
                    fk_perfil = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_tb_permissoes_modulo", x => x.codigo));

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    codigo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    usuario = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    senha = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    avaliacao = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    email_boas_vindas_enviado = table.Column<bool>(type: "bit", nullable: false),
                    perfil = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_Usuario", x => x.codigo));

            migrationBuilder.CreateTable(
                name: "tb_curso",
                columns: table => new
                {
                    codigo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    descricao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    avaliacao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    genero = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_curso", x => x.codigo);
                    table.ForeignKey(
                        name: "FK_tb_curso_tb_genero_genero",
                        column: x => x.genero,
                        principalTable: "tb_genero",
                        principalColumn: "codigo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tb_curso_path",
                columns: table => new
                {
                    codigo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    codigo_curso = table.Column<int>(type: "int", nullable: false),
                    path = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_curso_path", x => x.codigo);
                    table.ForeignKey(
                        name: "FK_tb_curso_path_tb_curso_codigo_curso",
                        column: x => x.codigo_curso,
                        principalTable: "tb_curso",
                        principalColumn: "codigo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tb_usuario_curso",
                columns: table => new
                {
                    codigo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    codigo_usuario = table.Column<int>(type: "int", nullable: false),
                    codigo_curso = table.Column<int>(type: "int", nullable: false),
                    data_matricula = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_usuario_curso", x => x.codigo);
                    table.ForeignKey(
                        name: "FK_tb_usuario_curso_Usuario_codigo_usuario",
                        column: x => x.codigo_usuario,
                        principalTable: "Usuario",
                        principalColumn: "codigo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tb_usuario_curso_tb_curso_codigo_curso",
                        column: x => x.codigo_curso,
                        principalTable: "tb_curso",
                        principalColumn: "codigo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(name: "IX_tb_curso_genero", table: "tb_curso", column: "genero");
            migrationBuilder.CreateIndex(name: "IX_tb_curso_path_codigo_curso", table: "tb_curso_path", column: "codigo_curso", unique: true);
            migrationBuilder.CreateIndex(name: "IX_tb_usuario_curso_codigo_curso", table: "tb_usuario_curso", column: "codigo_curso");
            migrationBuilder.CreateIndex(name: "IX_tb_usuario_curso_codigo_usuario", table: "tb_usuario_curso", column: "codigo_usuario");

            migrationBuilder.Sql("""
                SET IDENTITY_INSERT tb_genero ON;
                INSERT INTO tb_genero (codigo, nome) VALUES
                    (1, N'Programacao'),
                    (2, N'Culinaria'),
                    (3, N'Musica'),
                    (4, N'Automobilismo'),
                    (5, N'Design'),
                    (6, N'Artes Visuais');
                SET IDENTITY_INSERT tb_genero OFF;

                SET IDENTITY_INSERT tb_perfil ON;
                INSERT INTO tb_perfil (codigo, nome) VALUES
                    (1, N'Administrador'),
                    (2, N'Professor'),
                    (3, N'Aluno');
                SET IDENTITY_INSERT tb_perfil OFF;

                SET IDENTITY_INSERT tb_modulos ON;
                INSERT INTO tb_modulos (codigo, nome, rota, icone, hasChildren, childoff, ordem) VALUES
                    (1, N'Dashboard', N'/home', N'LayoutDashboard', 0, NULL, 1),
                    (2, N'Catalogo de Cursos', N'/home/cursos', N'BookOpen', 0, NULL, 2),
                    (3, N'Area do Aluno', N'/home/aluno', N'User', 1, NULL, 3),
                    (5, N'Configuracoes', N'/home/configuracao', N'Settings', 0, NULL, 5);
                SET IDENTITY_INSERT tb_modulos OFF;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "tb_curso_path");
            migrationBuilder.DropTable(name: "tb_permissoes_modulo");
            migrationBuilder.DropTable(name: "tb_perfil");
            migrationBuilder.DropTable(name: "tb_modulos");
            migrationBuilder.DropTable(name: "tb_usuario_curso");
            migrationBuilder.DropTable(name: "Usuario");
            migrationBuilder.DropTable(name: "tb_curso");
            migrationBuilder.DropTable(name: "tb_genero");
        }
    }
}
