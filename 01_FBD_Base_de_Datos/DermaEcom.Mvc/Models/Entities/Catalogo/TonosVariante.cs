using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("tonos_variante", Schema = "catalogo")]
public partial class TonosVariante
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_variante_sku")]
    public long IdVarianteSku { get; set; }

    [Column("ID_subtono")]
    public long IdSubtono { get; set; }

    [Column("ID_acabado")]
    public long IdAcabado { get; set; }

    [Column("codigo_tono_color")]
    [StringLength(30)]
    public string CodigoTonoColor { get; set; } = null!;

    [Column("nombre_tono")]
    [StringLength(60)]
    public string NombreTono { get; set; } = null!;

    [Column("color_hexadecimal")]
    [StringLength(7)]
    [Unicode(false)]
    public string ColorHexadecimal { get; set; } = null!;

    [Column("activo")]
    public bool Activo { get; set; }

    [Column("fecha_creacion", TypeName = "datetime2(3)")]
    public DateTime FechaCreacion { get; set; }

    [Column("creado_por")]
    public long CreadoPor { get; set; }

    [Column("fecha_modificacion", TypeName = "datetime2(3)")]
    public DateTime? FechaModificacion { get; set; }

    [Column("modificado_por")]
    public long? ModificadoPor { get; set; }

    [Column("fecha_baja", TypeName = "datetime2(3)")]
    public DateTime? FechaBaja { get; set; }

    [Column("eliminado_por")]
    public long? EliminadoPor { get; set; }

    [ForeignKey("IdVarianteSku")]
    [InverseProperty("TonosVarianteLista")]
    public virtual VariantesSku IdVarianteSkuNavigation { get; set; } = null!;

    [ForeignKey("IdSubtono")]
    [InverseProperty("TonosVarianteLista")]
    public virtual SubtonosMaquillaje IdSubtonoNavigation { get; set; } = null!;

    [ForeignKey("IdAcabado")]
    [InverseProperty("TonosVarianteLista")]
    public virtual AcabadosMaquillaje IdAcabadoNavigation { get; set; } = null!;

}
