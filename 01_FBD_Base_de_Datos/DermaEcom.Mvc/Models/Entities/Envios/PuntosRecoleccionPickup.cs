using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("puntos_recoleccion_pickup", Schema = "envios")]
public partial class PuntosRecoleccionPickup
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_transportista")]
    public long IdTransportista { get; set; }

    [Column("ID_almacen_origen")]
    public long IdAlmacenOrigen { get; set; }

    [Column("codigo_locker")]
    [StringLength(30)]
    public string CodigoLocker { get; set; } = null!;

    [Column("nombre_establecimiento")]
    [StringLength(100)]
    public string NombreEstablecimiento { get; set; } = null!;

    [Column("direccion_completa")]
    [StringLength(200)]
    public string DireccionCompleta { get; set; } = null!;

    [Column("horario_atencion")]
    [StringLength(100)]
    public string HorarioAtencion { get; set; } = null!;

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

    [ForeignKey("IdTransportista")]
    [InverseProperty("PuntosRecoleccionPickupLista")]
    public virtual TransportistasPaqueterias IdTransportistaNavigation { get; set; } = null!;

    [ForeignKey("IdAlmacenOrigen")]
    [InverseProperty("PuntosRecoleccionPickupLista")]
    public virtual AlmacenesCedis IdAlmacenOrigenNavigation { get; set; } = null!;

}
