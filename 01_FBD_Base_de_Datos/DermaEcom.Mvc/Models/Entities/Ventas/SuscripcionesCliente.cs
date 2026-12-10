using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("suscripciones_cliente", Schema = "ventas")]
public partial class SuscripcionesCliente
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("folio_suscripcion")]
    [StringLength(35)]
    public string FolioSuscripcion { get; set; } = null!;

    [Column("ID_cliente")]
    public long IdCliente { get; set; }

    [Column("ID_plan_suscripcion")]
    public long IdPlanSuscripcion { get; set; }

    [Column("ID_frecuencia_suscripcion")]
    public long IdFrecuenciaSuscripcion { get; set; }

    [Column("ID_direccion_entrega")]
    public long IdDireccionEntrega { get; set; }

    [Column("ID_metodo_tokenizado")]
    public long IdMetodoTokenizado { get; set; }

    [Column("fecha_inicio", TypeName = "date")]
    public DateOnly FechaInicio { get; set; }

    [Column("proxima_fecha_cobro", TypeName = "date")]
    public DateOnly ProximaFechaCobro { get; set; }

    [Column("estado_suscripcion")]
    [StringLength(20)]
    public string EstadoSuscripcion { get; set; } = null!;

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

    [ForeignKey("IdCliente")]
    [InverseProperty("SuscripcionesClienteLista")]
    public virtual Clientes IdClienteNavigation { get; set; } = null!;

    [ForeignKey("IdPlanSuscripcion")]
    [InverseProperty("SuscripcionesClienteLista")]
    public virtual PlanesSuscripcion IdPlanSuscripcionNavigation { get; set; } = null!;

    [ForeignKey("IdFrecuenciaSuscripcion")]
    [InverseProperty("SuscripcionesClienteLista")]
    public virtual FrecuenciasSuscripcion IdFrecuenciaSuscripcionNavigation { get; set; } = null!;

    [ForeignKey("IdDireccionEntrega")]
    [InverseProperty("SuscripcionesClienteLista")]
    public virtual Direcciones IdDireccionEntregaNavigation { get; set; } = null!;

    [ForeignKey("IdMetodoTokenizado")]
    [InverseProperty("SuscripcionesClienteLista")]
    public virtual MetodosPagoTokenizados IdMetodoTokenizadoNavigation { get; set; } = null!;

    [InverseProperty("IdSuscripcionClienteNavigation")]
    public virtual ICollection<SuscripcionesItems> SuscripcionesItemsLista { get; set; } = new List<SuscripcionesItems>();

    [InverseProperty("IdSuscripcionClienteNavigation")]
    public virtual ICollection<SuscripcionesCalendarioEntregas> SuscripcionesCalendarioEntregasLista { get; set; } = new List<SuscripcionesCalendarioEntregas>();

    [InverseProperty("IdSuscripcionClienteNavigation")]
    public virtual ICollection<SuscripcionesBitacoraEstados> SuscripcionesBitacoraEstadosLista { get; set; } = new List<SuscripcionesBitacoraEstados>();

}
