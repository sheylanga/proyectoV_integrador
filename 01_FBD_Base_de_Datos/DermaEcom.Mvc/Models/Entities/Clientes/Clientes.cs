using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("clientes", Schema = "clientes")]
public partial class Clientes
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_usuario")]
    public long IdUsuario { get; set; }

    [Column("nombres")]
    [StringLength(80)]
    public string Nombres { get; set; } = null!;

    [Column("primer_apellido")]
    [StringLength(60)]
    public string PrimerApellido { get; set; } = null!;

    [Column("segundo_apellido")]
    [StringLength(60)]
    public string? SegundoApellido { get; set; }

    [Column("fecha_nacimiento", TypeName = "date")]
    public DateOnly FechaNacimiento { get; set; }

    [Column("genero")]
    [StringLength(20)]
    public string? Genero { get; set; }

    [Column("curp")]
    [StringLength(18)]
    public string? Curp { get; set; }

    [Column("rfc")]
    [StringLength(13)]
    public string? Rfc { get; set; }

    [Column("telefono_fijo")]
    [StringLength(20)]
    public string? TelefonoFijo { get; set; }

    [Column("acepta_terminos")]
    public bool AceptaTerminos { get; set; }

    [Column("fecha_aceptacion_terminos", TypeName = "datetime2(3)")]
    public DateTime FechaAceptacionTerminos { get; set; }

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

    [ForeignKey("IdUsuario")]
    [InverseProperty("ClientesLista")]
    public virtual Usuarios IdUsuarioNavigation { get; set; } = null!;

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<Direcciones> DireccionesLista { get; set; } = new List<Direcciones>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<PerfilCutaneo> PerfilCutaneoLista { get; set; } = new List<PerfilCutaneo>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<ClienteCondiciones> ClienteCondicionesLista { get; set; } = new List<ClienteCondiciones>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<EvaluacionesDiagnostico> EvaluacionesDiagnosticoLista { get; set; } = new List<EvaluacionesDiagnostico>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<ConsentimientosPrivacidad> ConsentimientosPrivacidadLista { get; set; } = new List<ConsentimientosPrivacidad>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<SolicitudesArco> SolicitudesArcoLista { get; set; } = new List<SolicitudesArco>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<PreferenciasComunicacion> PreferenciasComunicacionLista { get; set; } = new List<PreferenciasComunicacion>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<MetodosPagoTokenizados> MetodosPagoTokenizadosLista { get; set; } = new List<MetodosPagoTokenizados>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<RutinasBelleza> RutinasBellezaLista { get; set; } = new List<RutinasBelleza>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<ListasDeseos> ListasDeseosLista { get; set; } = new List<ListasDeseos>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<Carritos> CarritosLista { get; set; } = new List<Carritos>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<SuscripcionesCliente> SuscripcionesClienteLista { get; set; } = new List<SuscripcionesCliente>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<Ordenes> OrdenesLista { get; set; } = new List<Ordenes>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<BilleteraElectronica> BilleteraElectronicaLista { get; set; } = new List<BilleteraElectronica>();

    [InverseProperty("IdClienteCompradorNavigation")]
    public virtual ICollection<TarjetasRegaloGiftcards> TarjetasRegaloGiftcardsLista { get; set; } = new List<TarjetasRegaloGiftcards>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<DatosFiscalesCliente> DatosFiscalesClienteLista { get; set; } = new List<DatosFiscalesCliente>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<RedencionesCupones> RedencionesCuponesLista { get; set; } = new List<RedencionesCupones>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<TicketsSoporte> TicketsSoporteLista { get; set; } = new List<TicketsSoporte>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<ReportesFarmacovigilancia> ReportesFarmacovigilanciaLista { get; set; } = new List<ReportesFarmacovigilancia>();

}
