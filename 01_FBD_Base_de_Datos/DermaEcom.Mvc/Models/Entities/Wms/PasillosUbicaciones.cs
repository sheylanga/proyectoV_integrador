using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("pasillos_ubicaciones", Schema = "wms")]
public partial class PasillosUbicaciones
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_zona_almacen")]
    public long IdZonaAlmacen { get; set; }

    [Column("codigo_ubicacion")]
    [StringLength(30)]
    public string CodigoUbicacion { get; set; } = null!;

    [Column("peso_maximo_kg", TypeName = "decimal(8, 2)")]
    public decimal PesoMaximoKg { get; set; }

    [Column("es_bloqueada_auditoria")]
    public bool EsBloqueadaAuditoria { get; set; }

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

    [ForeignKey("IdZonaAlmacen")]
    [InverseProperty("PasillosUbicacionesLista")]
    public virtual ZonasAlmacen IdZonaAlmacenNavigation { get; set; } = null!;

    [InverseProperty("IdUbicacionNavigation")]
    public virtual ICollection<InventarioLotesUbicacion> InventarioLotesUbicacionLista { get; set; } = new List<InventarioLotesUbicacion>();

}
