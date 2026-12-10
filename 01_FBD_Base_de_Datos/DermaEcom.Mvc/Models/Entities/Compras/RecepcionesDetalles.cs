using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("recepciones_detalles", Schema = "compras")]
public partial class RecepcionesDetalles
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_recepcion")]
    public long IdRecepcion { get; set; }

    [Column("ID_variante_sku")]
    public long IdVarianteSku { get; set; }

    [Column("cantidad_recibida_bultos")]
    public int CantidadRecibidaBultos { get; set; }

    [Column("cantidad_unidades_inspeccionadas")]
    public int CantidadUnidadesInspeccionadas { get; set; }

    [Column("temperatura_llegada_celsius", TypeName = "decimal(4, 1)")]
    public decimal? TemperaturaLlegadaCelsius { get; set; }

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

    [ForeignKey("IdRecepcion")]
    [InverseProperty("RecepcionesDetallesLista")]
    public virtual RecepcionesMercancia IdRecepcionNavigation { get; set; } = null!;

    [ForeignKey("IdVarianteSku")]
    [InverseProperty("RecepcionesDetallesLista")]
    public virtual VariantesSku IdVarianteSkuNavigation { get; set; } = null!;

    [InverseProperty("IdRecepcionDetalleNavigation")]
    public virtual ICollection<InspeccionesSanitariasQa> InspeccionesSanitariasQaLista { get; set; } = new List<InspeccionesSanitariasQa>();

}
