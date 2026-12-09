using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IsekaiDesnecessario.API.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Atributos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    Emoji = table.Column<string>(type: "TEXT", nullable: false),
                    Icone = table.Column<string>(type: "TEXT", nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", nullable: false),
                    Cor = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Atributos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposMissao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposMissao", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NomeUsuario = table.Column<string>(type: "TEXT", nullable: false),
                    SenhaHash = table.Column<string>(type: "TEXT", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UltimoLogin = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BonsHabitos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Habito = table.Column<string>(type: "TEXT", nullable: false),
                    Xp = table.Column<int>(type: "INTEGER", nullable: false),
                    Frequencia = table.Column<string>(type: "TEXT", nullable: false),
                    AtributoId = table.Column<int>(type: "INTEGER", nullable: true),
                    TravaDias = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BonsHabitos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BonsHabitos_Atributos_AtributoId",
                        column: x => x.AtributoId,
                        principalTable: "Atributos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Classes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    NomeFeminino = table.Column<string>(type: "TEXT", nullable: true),
                    Emoji = table.Column<string>(type: "TEXT", nullable: false),
                    AtributoId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Classes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Classes_Atributos_AtributoId",
                        column: x => x.AtributoId,
                        principalTable: "Atributos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MausHabitos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Habito = table.Column<string>(type: "TEXT", nullable: false),
                    Xp = table.Column<int>(type: "INTEGER", nullable: false),
                    Frequencia = table.Column<string>(type: "TEXT", nullable: false),
                    AtributoId = table.Column<int>(type: "INTEGER", nullable: true),
                    TravaDias = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MausHabitos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MausHabitos_Atributos_AtributoId",
                        column: x => x.AtributoId,
                        principalTable: "Atributos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Recompensas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", nullable: false),
                    Emoji = table.Column<string>(type: "TEXT", nullable: false),
                    Preco = table.Column<int>(type: "INTEGER", nullable: false),
                    Ativa = table.Column<bool>(type: "INTEGER", nullable: false),
                    AtributoId = table.Column<int>(type: "INTEGER", nullable: true),
                    PontosNecessarios = table.Column<int>(type: "INTEGER", nullable: false),
                    TravaDias = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recompensas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recompensas_Atributos_AtributoId",
                        column: x => x.AtributoId,
                        principalTable: "Atributos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Missoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Titulo = table.Column<string>(type: "TEXT", nullable: false),
                    TipoId = table.Column<int>(type: "INTEGER", nullable: false),
                    RecompensaXp = table.Column<int>(type: "INTEGER", nullable: false),
                    RecompensaMoedas = table.Column<int>(type: "INTEGER", nullable: false),
                    DataLimite = table.Column<DateTime>(type: "TEXT", nullable: true),
                    MissaoPrincipalId = table.Column<int>(type: "INTEGER", nullable: true),
                    AtributoId = table.Column<int>(type: "INTEGER", nullable: true),
                    TravaDias = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Missoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Missoes_Atributos_AtributoId",
                        column: x => x.AtributoId,
                        principalTable: "Atributos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Missoes_TiposMissao_TipoId",
                        column: x => x.TipoId,
                        principalTable: "TiposMissao",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BomHabitoClasse",
                columns: table => new
                {
                    BomHabitoId = table.Column<int>(type: "INTEGER", nullable: false),
                    ClassesId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BomHabitoClasse", x => new { x.BomHabitoId, x.ClassesId });
                    table.ForeignKey(
                        name: "FK_BomHabitoClasse_BonsHabitos_BomHabitoId",
                        column: x => x.BomHabitoId,
                        principalTable: "BonsHabitos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BomHabitoClasse_Classes_ClassesId",
                        column: x => x.ClassesId,
                        principalTable: "Classes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Perfis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UsuarioId = table.Column<int>(type: "INTEGER", nullable: true),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    Genero = table.Column<string>(type: "TEXT", nullable: true),
                    ClasseId = table.Column<int>(type: "INTEGER", nullable: true),
                    Xp = table.Column<int>(type: "INTEGER", nullable: false),
                    Moedas = table.Column<int>(type: "INTEGER", nullable: false),
                    Rank = table.Column<string>(type: "TEXT", nullable: false),
                    Titulo = table.Column<string>(type: "TEXT", nullable: false),
                    Nivel = table.Column<int>(type: "INTEGER", nullable: false),
                    ProximoNivelXp = table.Column<int>(type: "INTEGER", nullable: false),
                    FotoUrl = table.Column<string>(type: "TEXT", nullable: true),
                    XpHoje = table.Column<int>(type: "INTEGER", nullable: false),
                    DataXpHoje = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UltimaLootbox = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Principal = table.Column<bool>(type: "INTEGER", nullable: false),
                    PrincipalDesde = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DesafioRecusadoEm = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DesafioConcluidoEm = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Perfis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Perfis_Classes_ClasseId",
                        column: x => x.ClasseId,
                        principalTable: "Classes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Perfis_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ClasseMauHabito",
                columns: table => new
                {
                    ClassesId = table.Column<int>(type: "INTEGER", nullable: false),
                    MauHabitoId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClasseMauHabito", x => new { x.ClassesId, x.MauHabitoId });
                    table.ForeignKey(
                        name: "FK_ClasseMauHabito_Classes_ClassesId",
                        column: x => x.ClassesId,
                        principalTable: "Classes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClasseMauHabito_MausHabitos_MauHabitoId",
                        column: x => x.MauHabitoId,
                        principalTable: "MausHabitos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClasseRecompensa",
                columns: table => new
                {
                    ClassesId = table.Column<int>(type: "INTEGER", nullable: false),
                    RecompensaId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClasseRecompensa", x => new { x.ClassesId, x.RecompensaId });
                    table.ForeignKey(
                        name: "FK_ClasseRecompensa_Classes_ClassesId",
                        column: x => x.ClassesId,
                        principalTable: "Classes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClasseRecompensa_Recompensas_RecompensaId",
                        column: x => x.RecompensaId,
                        principalTable: "Recompensas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClasseMissao",
                columns: table => new
                {
                    ClassesId = table.Column<int>(type: "INTEGER", nullable: false),
                    MissaoId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClasseMissao", x => new { x.ClassesId, x.MissaoId });
                    table.ForeignKey(
                        name: "FK_ClasseMissao_Classes_ClassesId",
                        column: x => x.ClassesId,
                        principalTable: "Classes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClasseMissao_Missoes_MissaoId",
                        column: x => x.MissaoId,
                        principalTable: "Missoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DiarioAcoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PerfilId = table.Column<int>(type: "INTEGER", nullable: false),
                    Mensagem = table.Column<string>(type: "TEXT", nullable: false),
                    Emoji = table.Column<string>(type: "TEXT", nullable: false),
                    Tipo = table.Column<string>(type: "TEXT", nullable: false),
                    Data = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiarioAcoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DiarioAcoes_Perfis_PerfilId",
                        column: x => x.PerfilId,
                        principalTable: "Perfis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Experimentos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PerfilId = table.Column<int>(type: "INTEGER", nullable: false),
                    Titulo = table.Column<string>(type: "TEXT", nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", nullable: false),
                    DuracaoDias = table.Column<int>(type: "INTEGER", nullable: false),
                    DataInicio = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Ativo = table.Column<bool>(type: "INTEGER", nullable: false),
                    Convertido = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Experimentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Experimentos_Perfis_PerfilId",
                        column: x => x.PerfilId,
                        principalTable: "Perfis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HistoricoXp",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PerfilId = table.Column<int>(type: "INTEGER", nullable: false),
                    Data = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    XpHoje = table.Column<int>(type: "INTEGER", nullable: false),
                    Nivel = table.Column<int>(type: "INTEGER", nullable: false),
                    Moedas = table.Column<int>(type: "INTEGER", nullable: false),
                    XpPorHoraJson = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoricoXp", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistoricoXp_Perfis_PerfilId",
                        column: x => x.PerfilId,
                        principalTable: "Perfis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Inventario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PerfilId = table.Column<int>(type: "INTEGER", nullable: false),
                    RecompensaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    Emoji = table.Column<string>(type: "TEXT", nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", nullable: false),
                    Preco = table.Column<int>(type: "INTEGER", nullable: false),
                    DataCompra = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DataUso = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Usado = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inventario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Inventario_Perfis_PerfilId",
                        column: x => x.PerfilId,
                        principalTable: "Perfis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PerfilBonsHabitos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PerfilId = table.Column<int>(type: "INTEGER", nullable: false),
                    BomHabitoId = table.Column<int>(type: "INTEGER", nullable: false),
                    Ativo = table.Column<bool>(type: "INTEGER", nullable: false),
                    Streak = table.Column<int>(type: "INTEGER", nullable: false),
                    UltimaExecucao = table.Column<DateTime>(type: "TEXT", nullable: true),
                    TravadoAte = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerfilBonsHabitos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PerfilBonsHabitos_BonsHabitos_BomHabitoId",
                        column: x => x.BomHabitoId,
                        principalTable: "BonsHabitos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PerfilBonsHabitos_Perfis_PerfilId",
                        column: x => x.PerfilId,
                        principalTable: "Perfis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PerfilMausHabitos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PerfilId = table.Column<int>(type: "INTEGER", nullable: false),
                    MauHabitoId = table.Column<int>(type: "INTEGER", nullable: false),
                    Ativo = table.Column<bool>(type: "INTEGER", nullable: false),
                    Streak = table.Column<int>(type: "INTEGER", nullable: false),
                    UltimaExecucao = table.Column<DateTime>(type: "TEXT", nullable: true),
                    TravadoAte = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerfilMausHabitos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PerfilMausHabitos_MausHabitos_MauHabitoId",
                        column: x => x.MauHabitoId,
                        principalTable: "MausHabitos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PerfilMausHabitos_Perfis_PerfilId",
                        column: x => x.PerfilId,
                        principalTable: "Perfis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PerfilMissoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PerfilId = table.Column<int>(type: "INTEGER", nullable: false),
                    MissaoId = table.Column<int>(type: "INTEGER", nullable: false),
                    Ativo = table.Column<bool>(type: "INTEGER", nullable: false),
                    Concluida = table.Column<bool>(type: "INTEGER", nullable: false),
                    ConcluidaEm = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Streak = table.Column<int>(type: "INTEGER", nullable: false),
                    TravadoAte = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerfilMissoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PerfilMissoes_Missoes_MissaoId",
                        column: x => x.MissaoId,
                        principalTable: "Missoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PerfilMissoes_Perfis_PerfilId",
                        column: x => x.PerfilId,
                        principalTable: "Perfis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PerfilRecompensas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PerfilId = table.Column<int>(type: "INTEGER", nullable: false),
                    RecompensaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Ativo = table.Column<bool>(type: "INTEGER", nullable: false),
                    TravadoAte = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerfilRecompensas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PerfilRecompensas_Perfis_PerfilId",
                        column: x => x.PerfilId,
                        principalTable: "Perfis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PerfilRecompensas_Recompensas_RecompensaId",
                        column: x => x.RecompensaId,
                        principalTable: "Recompensas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PontosAtributos",
                columns: table => new
                {
                    PerfilId = table.Column<int>(type: "INTEGER", nullable: false),
                    AtributoId = table.Column<int>(type: "INTEGER", nullable: false),
                    Total = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PontosAtributos", x => new { x.PerfilId, x.AtributoId });
                    table.ForeignKey(
                        name: "FK_PontosAtributos_Atributos_AtributoId",
                        column: x => x.AtributoId,
                        principalTable: "Atributos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PontosAtributos_Perfis_PerfilId",
                        column: x => x.PerfilId,
                        principalTable: "Perfis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SnapshotsAtributo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PerfilId = table.Column<int>(type: "INTEGER", nullable: false),
                    AtributoId = table.Column<int>(type: "INTEGER", nullable: false),
                    Pontos = table.Column<int>(type: "INTEGER", nullable: false),
                    Data = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SnapshotsAtributo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SnapshotsAtributo_Atributos_AtributoId",
                        column: x => x.AtributoId,
                        principalTable: "Atributos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SnapshotsAtributo_Perfis_PerfilId",
                        column: x => x.PerfilId,
                        principalTable: "Perfis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExperimentosDia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ExperimentoId = table.Column<int>(type: "INTEGER", nullable: false),
                    Data = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperimentosDia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExperimentosDia_Experimentos_ExperimentoId",
                        column: x => x.ExperimentoId,
                        principalTable: "Experimentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Atributos",
                columns: new[] { "Id", "Cor", "Descricao", "Emoji", "Icone", "Nome" },
                values: new object[,]
                {
                    { 1, "#58a6ff", "Estudar, fazer cursos, resolver exercícios", "🧠", "inteligencia", "Inteligência" },
                    { 2, "#bc8cff", "Ler livros, podcasts, reflexão", "📚", "sabedoria", "Sabedoria" },
                    { 3, "#3fb950", "Treinar, academia, exercícios físicos", "💪", "fisico", "Físico" },
                    { 4, "#f78166", "Tarefas domésticas, rotina, pontualidade", "⚙️", "disciplina", "Disciplina" },
                    { 5, "#ffd700", "Pomodoro, sem celular, deep work", "🎯", "foco", "Foco" },
                    { 6, "#f85149", "Sono, hidratação, dieta, pausas", "❤️", "vitalidade", "Vitalidade" }
                });

            migrationBuilder.InsertData(
                table: "TiposMissao",
                columns: new[] { "Id", "Nome" },
                values: new object[,]
                {
                    { 1, "Principal" },
                    { 2, "Secundária" },
                    { 3, "Desafio" }
                });

            migrationBuilder.InsertData(
                table: "Classes",
                columns: new[] { "Id", "AtributoId", "Emoji", "Nome", "NomeFeminino" },
                values: new object[,]
                {
                    { 1, 1, "🧙", "Mago", "Maga" },
                    { 2, 2, "🎵", "Bardo", "Barda" },
                    { 3, 3, "⚔️", "Guerreiro", "Guerreira" },
                    { 4, 4, "🛡️", "Escudeiro", "Escudeira" },
                    { 5, 5, "🎯", "Executor", "Executora" },
                    { 6, 6, "✨", "Clérigo", "Clériga" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BomHabitoClasse_ClassesId",
                table: "BomHabitoClasse",
                column: "ClassesId");

            migrationBuilder.CreateIndex(
                name: "IX_BonsHabitos_AtributoId",
                table: "BonsHabitos",
                column: "AtributoId");

            migrationBuilder.CreateIndex(
                name: "IX_ClasseMauHabito_MauHabitoId",
                table: "ClasseMauHabito",
                column: "MauHabitoId");

            migrationBuilder.CreateIndex(
                name: "IX_ClasseMissao_MissaoId",
                table: "ClasseMissao",
                column: "MissaoId");

            migrationBuilder.CreateIndex(
                name: "IX_ClasseRecompensa_RecompensaId",
                table: "ClasseRecompensa",
                column: "RecompensaId");

            migrationBuilder.CreateIndex(
                name: "IX_Classes_AtributoId",
                table: "Classes",
                column: "AtributoId");

            migrationBuilder.CreateIndex(
                name: "IX_DiarioAcoes_PerfilId",
                table: "DiarioAcoes",
                column: "PerfilId");

            migrationBuilder.CreateIndex(
                name: "IX_Experimentos_PerfilId",
                table: "Experimentos",
                column: "PerfilId");

            migrationBuilder.CreateIndex(
                name: "IX_ExperimentosDia_ExperimentoId",
                table: "ExperimentosDia",
                column: "ExperimentoId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoricoXp_PerfilId",
                table: "HistoricoXp",
                column: "PerfilId");

            migrationBuilder.CreateIndex(
                name: "IX_Inventario_PerfilId",
                table: "Inventario",
                column: "PerfilId");

            migrationBuilder.CreateIndex(
                name: "IX_MausHabitos_AtributoId",
                table: "MausHabitos",
                column: "AtributoId");

            migrationBuilder.CreateIndex(
                name: "IX_Missoes_AtributoId",
                table: "Missoes",
                column: "AtributoId");

            migrationBuilder.CreateIndex(
                name: "IX_Missoes_TipoId",
                table: "Missoes",
                column: "TipoId");

            migrationBuilder.CreateIndex(
                name: "IX_PerfilBonsHabitos_BomHabitoId",
                table: "PerfilBonsHabitos",
                column: "BomHabitoId");

            migrationBuilder.CreateIndex(
                name: "IX_PerfilBonsHabitos_PerfilId_BomHabitoId",
                table: "PerfilBonsHabitos",
                columns: new[] { "PerfilId", "BomHabitoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PerfilMausHabitos_MauHabitoId",
                table: "PerfilMausHabitos",
                column: "MauHabitoId");

            migrationBuilder.CreateIndex(
                name: "IX_PerfilMausHabitos_PerfilId_MauHabitoId",
                table: "PerfilMausHabitos",
                columns: new[] { "PerfilId", "MauHabitoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PerfilMissoes_MissaoId",
                table: "PerfilMissoes",
                column: "MissaoId");

            migrationBuilder.CreateIndex(
                name: "IX_PerfilMissoes_PerfilId_MissaoId",
                table: "PerfilMissoes",
                columns: new[] { "PerfilId", "MissaoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PerfilRecompensas_PerfilId_RecompensaId",
                table: "PerfilRecompensas",
                columns: new[] { "PerfilId", "RecompensaId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PerfilRecompensas_RecompensaId",
                table: "PerfilRecompensas",
                column: "RecompensaId");

            migrationBuilder.CreateIndex(
                name: "IX_Perfis_ClasseId",
                table: "Perfis",
                column: "ClasseId");

            migrationBuilder.CreateIndex(
                name: "IX_Perfis_UsuarioId",
                table: "Perfis",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_PontosAtributos_AtributoId",
                table: "PontosAtributos",
                column: "AtributoId");

            migrationBuilder.CreateIndex(
                name: "IX_Recompensas_AtributoId",
                table: "Recompensas",
                column: "AtributoId");

            migrationBuilder.CreateIndex(
                name: "IX_SnapshotsAtributo_AtributoId",
                table: "SnapshotsAtributo",
                column: "AtributoId");

            migrationBuilder.CreateIndex(
                name: "IX_SnapshotsAtributo_PerfilId",
                table: "SnapshotsAtributo",
                column: "PerfilId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_NomeUsuario",
                table: "Usuarios",
                column: "NomeUsuario",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BomHabitoClasse");

            migrationBuilder.DropTable(
                name: "ClasseMauHabito");

            migrationBuilder.DropTable(
                name: "ClasseMissao");

            migrationBuilder.DropTable(
                name: "ClasseRecompensa");

            migrationBuilder.DropTable(
                name: "DiarioAcoes");

            migrationBuilder.DropTable(
                name: "ExperimentosDia");

            migrationBuilder.DropTable(
                name: "HistoricoXp");

            migrationBuilder.DropTable(
                name: "Inventario");

            migrationBuilder.DropTable(
                name: "PerfilBonsHabitos");

            migrationBuilder.DropTable(
                name: "PerfilMausHabitos");

            migrationBuilder.DropTable(
                name: "PerfilMissoes");

            migrationBuilder.DropTable(
                name: "PerfilRecompensas");

            migrationBuilder.DropTable(
                name: "PontosAtributos");

            migrationBuilder.DropTable(
                name: "SnapshotsAtributo");

            migrationBuilder.DropTable(
                name: "Experimentos");

            migrationBuilder.DropTable(
                name: "BonsHabitos");

            migrationBuilder.DropTable(
                name: "MausHabitos");

            migrationBuilder.DropTable(
                name: "Missoes");

            migrationBuilder.DropTable(
                name: "Recompensas");

            migrationBuilder.DropTable(
                name: "Perfis");

            migrationBuilder.DropTable(
                name: "TiposMissao");

            migrationBuilder.DropTable(
                name: "Classes");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Atributos");
        }
    }
}
