using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("tarifas_zonas_postales", Schema = "envios")]
public partial class TarifasZonasPostales
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_transportista")]
    public long IdTransportista { get; set; }

    [Column("ID_servicio_envio")]
    public long IdServicioEnvio { get; set; }

    [Column("codigo_postal_origen_prefijo")]
    [StringLength(3)]
    [Unicode(false)]
    public string CodigoPostalOrigenPrefijo { get; set; } = null!;

    [Column("codigo_postal_destino_prefijo")]
    [StringLength(3)]
    [Unicode(false)]
    public string CodigoPostalDestinoPrefijo { get; set; } = null!;

    [Column("peso_limite_kg", TypeName = "decimal(6, 2)")]
    public decimal PesoLimiteKg { get; set; }

    [Column("costo_base_envio", TypeName = "decimal(12, 2)")]
    public decimal CostoBaseEnvio { get; set; }

    [Column("costo_kg_adicional", TypeName = "decimal(12, 2)")]
    public decimal CostoKgAdicional { get; set; }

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
    [InverseProperty("TarifasZonasPostalesLista")]
    public virtual TransportistasPaqueterias IdTransportistaNavigation { get; set; } = null!;

    [ForeignKey("IdServicioEnvio")]
    [InverseProperty("TarifasZonasPostalesLista")]
    public virtual TiposServicioEnvio IdServicioEnvioNavigation { get; set; } = null!;

}
