using System;
using System.Collections.Generic;
using LemmitHigiene.App.core.model;
using Microsoft.EntityFrameworkCore;

namespace LemmitHigiene.App.infra.db;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TbHigienizacaoStg> TbHigienizacaoStgs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TbHigienizacaoStg>(entity =>
        {
            entity.HasKey(e => e.IdStg).HasName("PK__tb_higie__6D6CDB0AB7423476");

            entity.ToTable("tb_higienizacao_stg");

            entity.Property(e => e.IdStg).HasColumnName("id_stg");
            entity.Property(e => e.Col001)
                .IsUnicode(false)
                .HasColumnName("col_001");
            entity.Property(e => e.Col002)
                .IsUnicode(false)
                .HasColumnName("col_002");
            entity.Property(e => e.Col003)
                .IsUnicode(false)
                .HasColumnName("col_003");
            entity.Property(e => e.Col004)
                .IsUnicode(false)
                .HasColumnName("col_004");
            entity.Property(e => e.Col005)
                .IsUnicode(false)
                .HasColumnName("col_005");
            entity.Property(e => e.Col006)
                .IsUnicode(false)
                .HasColumnName("col_006");
            entity.Property(e => e.Col007)
                .IsUnicode(false)
                .HasColumnName("col_007");
            entity.Property(e => e.Col008)
                .IsUnicode(false)
                .HasColumnName("col_008");
            entity.Property(e => e.Col009)
                .IsUnicode(false)
                .HasColumnName("col_009");
            entity.Property(e => e.Col010)
                .IsUnicode(false)
                .HasColumnName("col_010");
            entity.Property(e => e.Col011)
                .IsUnicode(false)
                .HasColumnName("col_011");
            entity.Property(e => e.Col012)
                .IsUnicode(false)
                .HasColumnName("col_012");
            entity.Property(e => e.Col013)
                .IsUnicode(false)
                .HasColumnName("col_013");
            entity.Property(e => e.Col014)
                .IsUnicode(false)
                .HasColumnName("col_014");
            entity.Property(e => e.Col015)
                .IsUnicode(false)
                .HasColumnName("col_015");
            entity.Property(e => e.Col016)
                .IsUnicode(false)
                .HasColumnName("col_016");
            entity.Property(e => e.Col017)
                .IsUnicode(false)
                .HasColumnName("col_017");
            entity.Property(e => e.Col018)
                .IsUnicode(false)
                .HasColumnName("col_018");
            entity.Property(e => e.Col019)
                .IsUnicode(false)
                .HasColumnName("col_019");
            entity.Property(e => e.Col020)
                .IsUnicode(false)
                .HasColumnName("col_020");
            entity.Property(e => e.Col021)
                .IsUnicode(false)
                .HasColumnName("col_021");
            entity.Property(e => e.Col022)
                .IsUnicode(false)
                .HasColumnName("col_022");
            entity.Property(e => e.Col023)
                .IsUnicode(false)
                .HasColumnName("col_023");
            entity.Property(e => e.Col024)
                .IsUnicode(false)
                .HasColumnName("col_024");
            entity.Property(e => e.Col025)
                .IsUnicode(false)
                .HasColumnName("col_025");
            entity.Property(e => e.Col026)
                .IsUnicode(false)
                .HasColumnName("col_026");
            entity.Property(e => e.Col027)
                .IsUnicode(false)
                .HasColumnName("col_027");
            entity.Property(e => e.Col028)
                .IsUnicode(false)
                .HasColumnName("col_028");
            entity.Property(e => e.Col029)
                .IsUnicode(false)
                .HasColumnName("col_029");
            entity.Property(e => e.Col030)
                .IsUnicode(false)
                .HasColumnName("col_030");
            entity.Property(e => e.Col031)
                .IsUnicode(false)
                .HasColumnName("col_031");
            entity.Property(e => e.Col032)
                .IsUnicode(false)
                .HasColumnName("col_032");
            entity.Property(e => e.Col033)
                .IsUnicode(false)
                .HasColumnName("col_033");
            entity.Property(e => e.Col034)
                .IsUnicode(false)
                .HasColumnName("col_034");
            entity.Property(e => e.Col035)
                .IsUnicode(false)
                .HasColumnName("col_035");
            entity.Property(e => e.Col036)
                .IsUnicode(false)
                .HasColumnName("col_036");
            entity.Property(e => e.Col037)
                .IsUnicode(false)
                .HasColumnName("col_037");
            entity.Property(e => e.Col038)
                .IsUnicode(false)
                .HasColumnName("col_038");
            entity.Property(e => e.Col039)
                .IsUnicode(false)
                .HasColumnName("col_039");
            entity.Property(e => e.Col040)
                .IsUnicode(false)
                .HasColumnName("col_040");
            entity.Property(e => e.Col041)
                .IsUnicode(false)
                .HasColumnName("col_041");
            entity.Property(e => e.Col042)
                .IsUnicode(false)
                .HasColumnName("col_042");
            entity.Property(e => e.Col043)
                .IsUnicode(false)
                .HasColumnName("col_043");
            entity.Property(e => e.Col044)
                .IsUnicode(false)
                .HasColumnName("col_044");
            entity.Property(e => e.Col045)
                .IsUnicode(false)
                .HasColumnName("col_045");
            entity.Property(e => e.Col046)
                .IsUnicode(false)
                .HasColumnName("col_046");
            entity.Property(e => e.Col047)
                .IsUnicode(false)
                .HasColumnName("col_047");
            entity.Property(e => e.Col048)
                .IsUnicode(false)
                .HasColumnName("col_048");
            entity.Property(e => e.Col049)
                .IsUnicode(false)
                .HasColumnName("col_049");
            entity.Property(e => e.Col050)
                .IsUnicode(false)
                .HasColumnName("col_050");
            entity.Property(e => e.Col051)
                .IsUnicode(false)
                .HasColumnName("col_051");
            entity.Property(e => e.Col052)
                .IsUnicode(false)
                .HasColumnName("col_052");
            entity.Property(e => e.Col053)
                .IsUnicode(false)
                .HasColumnName("col_053");
            entity.Property(e => e.Col054)
                .IsUnicode(false)
                .HasColumnName("col_054");
            entity.Property(e => e.Col055)
                .IsUnicode(false)
                .HasColumnName("col_055");
            entity.Property(e => e.Col056)
                .IsUnicode(false)
                .HasColumnName("col_056");
            entity.Property(e => e.Col057)
                .IsUnicode(false)
                .HasColumnName("col_057");
            entity.Property(e => e.Col058)
                .IsUnicode(false)
                .HasColumnName("col_058");
            entity.Property(e => e.Col059)
                .IsUnicode(false)
                .HasColumnName("col_059");
            entity.Property(e => e.Col060)
                .IsUnicode(false)
                .HasColumnName("col_060");
            entity.Property(e => e.Col061)
                .IsUnicode(false)
                .HasColumnName("col_061");
            entity.Property(e => e.Col062)
                .IsUnicode(false)
                .HasColumnName("col_062");
            entity.Property(e => e.Col063)
                .IsUnicode(false)
                .HasColumnName("col_063");
            entity.Property(e => e.Col064)
                .IsUnicode(false)
                .HasColumnName("col_064");
            entity.Property(e => e.Col065)
                .IsUnicode(false)
                .HasColumnName("col_065");
            entity.Property(e => e.Col066)
                .IsUnicode(false)
                .HasColumnName("col_066");
            entity.Property(e => e.Col067)
                .IsUnicode(false)
                .HasColumnName("col_067");
            entity.Property(e => e.Col068)
                .IsUnicode(false)
                .HasColumnName("col_068");
            entity.Property(e => e.Col069)
                .IsUnicode(false)
                .HasColumnName("col_069");
            entity.Property(e => e.Col070)
                .IsUnicode(false)
                .HasColumnName("col_070");
            entity.Property(e => e.Col071)
                .IsUnicode(false)
                .HasColumnName("col_071");
            entity.Property(e => e.Col072)
                .IsUnicode(false)
                .HasColumnName("col_072");
            entity.Property(e => e.Col073)
                .IsUnicode(false)
                .HasColumnName("col_073");
            entity.Property(e => e.Col074)
                .IsUnicode(false)
                .HasColumnName("col_074");
            entity.Property(e => e.Col075)
                .IsUnicode(false)
                .HasColumnName("col_075");
            entity.Property(e => e.Col076)
                .IsUnicode(false)
                .HasColumnName("col_076");
            entity.Property(e => e.Col077)
                .IsUnicode(false)
                .HasColumnName("col_077");
            entity.Property(e => e.Col078)
                .IsUnicode(false)
                .HasColumnName("col_078");
            entity.Property(e => e.Col079)
                .IsUnicode(false)
                .HasColumnName("col_079");
            entity.Property(e => e.Col080)
                .IsUnicode(false)
                .HasColumnName("col_080");
            entity.Property(e => e.Col081)
                .IsUnicode(false)
                .HasColumnName("col_081");
            entity.Property(e => e.Col082)
                .IsUnicode(false)
                .HasColumnName("col_082");
            entity.Property(e => e.Col083)
                .IsUnicode(false)
                .HasColumnName("col_083");
            entity.Property(e => e.Col084)
                .IsUnicode(false)
                .HasColumnName("col_084");
            entity.Property(e => e.Col085)
                .IsUnicode(false)
                .HasColumnName("col_085");
            entity.Property(e => e.Col086)
                .IsUnicode(false)
                .HasColumnName("col_086");
            entity.Property(e => e.Col087)
                .IsUnicode(false)
                .HasColumnName("col_087");
            entity.Property(e => e.Col088)
                .IsUnicode(false)
                .HasColumnName("col_088");
            entity.Property(e => e.Col089)
                .IsUnicode(false)
                .HasColumnName("col_089");
            entity.Property(e => e.Col090)
                .IsUnicode(false)
                .HasColumnName("col_090");
            entity.Property(e => e.Col091)
                .IsUnicode(false)
                .HasColumnName("col_091");
            entity.Property(e => e.Col092)
                .IsUnicode(false)
                .HasColumnName("col_092");
            entity.Property(e => e.Col093)
                .IsUnicode(false)
                .HasColumnName("col_093");
            entity.Property(e => e.Col094)
                .IsUnicode(false)
                .HasColumnName("col_094");
            entity.Property(e => e.Col095)
                .IsUnicode(false)
                .HasColumnName("col_095");
            entity.Property(e => e.Col096)
                .IsUnicode(false)
                .HasColumnName("col_096");
            entity.Property(e => e.Col097)
                .IsUnicode(false)
                .HasColumnName("col_097");
            entity.Property(e => e.Col098)
                .IsUnicode(false)
                .HasColumnName("col_098");
            entity.Property(e => e.Col099)
                .IsUnicode(false)
                .HasColumnName("col_099");
            entity.Property(e => e.Col100)
                .IsUnicode(false)
                .HasColumnName("col_100");
            entity.Property(e => e.IdLote).HasColumnName("id_lote");
            entity.Property(e => e.NrLinha).HasColumnName("nr_linha");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
