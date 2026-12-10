using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("consentimientos_privacidad", Schema = "clientes")]
public partial class ConsentimientosPrivacidad
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_cliente")]
    public long IdCliente { get; set; }

    [Column("version_aviso_privacidad")]
    [StringLength(20)]
    public string VersionAvisoPrivacidad { get; set; } = null!;

    [Column("acepta_finalidades_primarias")]
    public bool AceptaFinalidadesPrimarias { get; set; }

    [Column("acepta_finalidades_secundarias_marketing")]
    public bool AceptaFinalidadesSecundariasMarketing { get; set; }

    [Column("acepta_tratamiento_datos_salud_sensibles")]
    public bool AceptaTratamientoDatosSaludSensibles { get; set; }

    [Column("direccion_ip_firma")]
    [StringLength(45)]
    public string DireccionIpFirma { get; set; } = null!;

    [Column("medio_consentimiento")]
    [StringLength(30)]
    public string MedioConsentimiento { get; set; } = null!;

    [Column("fecha_consentimiento", TypeName = "datetime2(3)")]
    public DateTime FechaConsentimiento { get; set; }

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
    [InverseProperty("ConsentimientosPrivacidadLista")]
    public virtual Clientes IdClienteNavigation { get; set; } = null!;

}
