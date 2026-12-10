using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("despachos_orden", Schema = "envios")]
public partial class DespachosOrden
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("folio_despacho")]
    [StringLength(35)]
    public string FolioDespacho { get; set; } = null!;

    [Column("ID_orden_split")]
    public long IdOrdenSplit { get; set; }

    [Column("ID_transportista")]
    public long IdTransportista { get; set; }

    [Column("ID_servicio_envio")]
    public long IdServicioEnvio { get; set; }

    [Column("fecha_recoleccion_paqueteria", TypeName = "datetime2(3)")]
    public DateTime? FechaRecoleccionPaqueteria { get; set; }

    [Column("fecha_promesa_entrega", TypeName = "date")]
    public DateOnly FechaPromesaEntrega { get; set; }

    [Column("fecha_entrega_real", TypeName = "datetime2(3)")]
    public DateTime? FechaEntregaReal { get; set; }

    [Column("estado_envio")]
    [StringLength(25)]
    public string EstadoEnvio { get; set; } = null!;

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

    [ForeignKey("IdOrdenSplit")]
    [InverseProperty("DespachosOrdenLista")]
    public virtual OrdenesSplitsAlmacen IdOrdenSplitNavigation { get; set; } = null!;

    [ForeignKey("IdTransportista")]
    [InverseProperty("DespachosOrdenLista")]
    public virtual TransportistasPaqueterias IdTransportistaNavigation { get; set; } = null!;

    [ForeignKey("IdServicioEnvio")]
    [InverseProperty("DespachosOrdenLista")]
    public virtual TiposServicioEnvio IdServicioEnvioNavigation { get; set; } = null!;

    [InverseProperty("IdDespachoNavigation")]
    public virtual ICollection<PaquetesBultos> PaquetesBultosLista { get; set; } = new List<PaquetesBultos>();

    [InverseProperty("IdDespachoNavigation")]
    public virtual ICollection<IntentosEntregaFallidos> IntentosEntregaFallidosLista { get; set; } = new List<IntentosEntregaFallidos>();

    [InverseProperty("IdDespachoNavigation")]
    public virtual ICollection<IncidenciasLogisticas> IncidenciasLogisticasLista { get; set; } = new List<IncidenciasLogisticas>();

    [InverseProperty("IdDespachoNavigation")]
    public virtual ICollection<SegurosMercancia> SegurosMercanciaLista { get; set; } = new List<SegurosMercancia>();

}
