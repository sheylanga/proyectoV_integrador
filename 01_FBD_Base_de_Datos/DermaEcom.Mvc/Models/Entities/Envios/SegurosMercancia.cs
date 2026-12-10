using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("seguros_mercancia", Schema = "envios")]
public partial class SegurosMercancia
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_despacho")]
    public long IdDespacho { get; set; }

    [Column("aseguradora")]
    [StringLength(100)]
    public string Aseguradora { get; set; } = null!;

    [Column("numero_poliza")]
    [StringLength(60)]
    public string NumeroPoliza { get; set; } = null!;

    [Column("valor_asegurado", TypeName = "decimal(12, 2)")]
    public decimal ValorAsegurado { get; set; }

    [Column("costo_prima", TypeName = "decimal(12, 2)")]
    public decimal CostoPrima { get; set; }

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

    [ForeignKey("IdDespacho")]
    [InverseProperty("SegurosMercanciaLista")]
    public virtual DespachosOrden IdDespachoNavigation { get; set; } = null!;

}
