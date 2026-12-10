using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("suscripciones_items", Schema = "ventas")]
public partial class SuscripcionesItems
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_suscripcion_cliente")]
    public long IdSuscripcionCliente { get; set; }

    [Column("ID_variante_sku")]
    public long IdVarianteSku { get; set; }

    [Column("cantidad")]
    public int Cantidad { get; set; }

    [Column("precio_congelado_suscripcion", TypeName = "decimal(12, 2)")]
    public decimal PrecioCongeladoSuscripcion { get; set; }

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

    [ForeignKey("IdSuscripcionCliente")]
    [InverseProperty("SuscripcionesItemsLista")]
    public virtual SuscripcionesCliente IdSuscripcionClienteNavigation { get; set; } = null!;

    [ForeignKey("IdVarianteSku")]
    [InverseProperty("SuscripcionesItemsLista")]
    public virtual VariantesSku IdVarianteSkuNavigation { get; set; } = null!;

}
