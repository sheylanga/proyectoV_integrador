using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("eventos_tracking_bitacora", Schema = "envios")]
public partial class EventosTrackingBitacora
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_guia_rastreo")]
    public long IdGuiaRastreo { get; set; }

    [Column("codigo_estatus_paqueteria")]
    [StringLength(40)]
    public string CodigoEstatusPaqueteria { get; set; } = null!;

    [Column("descripcion_evento")]
    [StringLength(250)]
    public string DescripcionEvento { get; set; } = null!;

    [Column("ubicacion_ciudad_evento")]
    [StringLength(100)]
    public string UbicacionCiudadEvento { get; set; } = null!;

    [Column("fecha_hora_evento", TypeName = "datetime2(3)")]
    public DateTime FechaHoraEvento { get; set; }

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

    [ForeignKey("IdGuiaRastreo")]
    [InverseProperty("EventosTrackingBitacoraLista")]
    public virtual GuiasRastreo IdGuiaRastreoNavigation { get; set; } = null!;

}
