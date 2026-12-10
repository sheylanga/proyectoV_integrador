using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("multimedia_variantes", Schema = "catalogo")]
public partial class MultimediaVariantes
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_variante_sku")]
    public long IdVarianteSku { get; set; }

    [Column("tipo_archivo")]
    [StringLength(20)]
    public string TipoArchivo { get; set; } = null!;

    [Column("url_recurso")]
    [StringLength(350)]
    public string UrlRecurso { get; set; } = null!;

    [Column("texto_alternativo_accesibilidad")]
    [StringLength(150)]
    public string TextoAlternativoAccesibilidad { get; set; } = null!;

    [Column("numero_orden")]
    public int NumeroOrden { get; set; }

    [Column("es_imagen_principal")]
    public bool EsImagenPrincipal { get; set; }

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
    [InverseProperty("MultimediaVariantesLista")]
    public virtual VariantesSku IdVarianteSkuNavigation { get; set; } = null!;

}
