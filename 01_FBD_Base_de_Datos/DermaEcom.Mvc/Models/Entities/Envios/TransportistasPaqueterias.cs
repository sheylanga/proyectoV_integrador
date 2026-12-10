using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("transportistas_paqueterias", Schema = "envios")]
public partial class TransportistasPaqueterias
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_transportista")]
    [StringLength(20)]
    public string CodigoTransportista { get; set; } = null!;

    [Column("nombre_comercial")]
    [StringLength(60)]
    public string NombreComercial { get; set; } = null!;

    [Column("api_endpoint_tracking")]
    [StringLength(250)]
    public string ApiEndpointTracking { get; set; } = null!;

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

    [InverseProperty("IdTransportistaNavigation")]
    public virtual ICollection<TarifasZonasPostales> TarifasZonasPostalesLista { get; set; } = new List<TarifasZonasPostales>();

    [InverseProperty("IdTransportistaNavigation")]
    public virtual ICollection<DespachosOrden> DespachosOrdenLista { get; set; } = new List<DespachosOrden>();

    [InverseProperty("IdTransportistaNavigation")]
    public virtual ICollection<PuntosRecoleccionPickup> PuntosRecoleccionPickupLista { get; set; } = new List<PuntosRecoleccionPickup>();

}
