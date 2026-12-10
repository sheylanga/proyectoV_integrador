using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("ordenes_notas_instrucciones", Schema = "ventas")]
public partial class OrdenesNotasInstrucciones
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_orden")]
    public long IdOrden { get; set; }

    [Column("es_para_regalo")]
    public bool EsParaRegalo { get; set; }

    [Column("mensaje_tarjeta_regalo")]
    [StringLength(300)]
    public string? MensajeTarjetaRegalo { get; set; }

    [Column("instrucciones_entrega_repartidor")]
    [StringLength(300)]
    public string? InstruccionesEntregaRepartidor { get; set; }

    [Column("empaque_especial_ecologico")]
    public bool EmpaqueEspecialEcologico { get; set; }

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

    [ForeignKey("IdOrden")]
    [InverseProperty("OrdenesNotasInstruccionesLista")]
    public virtual Ordenes IdOrdenNavigation { get; set; } = null!;

}
