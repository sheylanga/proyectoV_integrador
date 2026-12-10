using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("almacenes_cedis", Schema = "wms")]
public partial class AlmacenesCedis
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_almacen")]
    [StringLength(20)]
    public string CodigoAlmacen { get; set; } = null!;

    [Column("nombre_almacen")]
    [StringLength(100)]
    public string NombreAlmacen { get; set; } = null!;

    [Column("calle_numero")]
    [StringLength(150)]
    public string CalleNumero { get; set; } = null!;

    [Column("codigo_postal")]
    [StringLength(10)]
    [Unicode(false)]
    public string CodigoPostal { get; set; } = null!;

    [Column("ciudad")]
    [StringLength(80)]
    public string Ciudad { get; set; } = null!;

    [Column("capacidad_volumetrica_m3", TypeName = "decimal(10, 2)")]
    public decimal CapacidadVolumetricaM3 { get; set; }

    [Column("cuenta_con_cadena_frio")]
    public bool CuentaConCadenaFrio { get; set; }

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

    [InverseProperty("IdAlmacenNavigation")]
    public virtual ICollection<ZonasAlmacen> ZonasAlmacenLista { get; set; } = new List<ZonasAlmacen>();

    [InverseProperty("IdAlmacenOrigenNavigation")]
    public virtual ICollection<TransferenciasAlmacenes> TransferenciasAlmacenesAlmacenOrigen { get; set; } = new List<TransferenciasAlmacenes>();

    [InverseProperty("IdAlmacenDestinoNavigation")]
    public virtual ICollection<TransferenciasAlmacenes> TransferenciasAlmacenesAlmacenDestino { get; set; } = new List<TransferenciasAlmacenes>();

    [InverseProperty("IdAlmacenNavigation")]
    public virtual ICollection<ConteosCiclicosAuditoria> ConteosCiclicosAuditoriaLista { get; set; } = new List<ConteosCiclicosAuditoria>();

    [InverseProperty("IdAlmacenOrigenNavigation")]
    public virtual ICollection<PuntosRecoleccionPickup> PuntosRecoleccionPickupLista { get; set; } = new List<PuntosRecoleccionPickup>();

}
