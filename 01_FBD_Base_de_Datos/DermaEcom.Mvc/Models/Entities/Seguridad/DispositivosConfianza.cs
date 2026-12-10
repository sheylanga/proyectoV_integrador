using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("dispositivos_confianza", Schema = "seguridad")]
public partial class DispositivosConfianza
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_usuario")]
    public long IdUsuario { get; set; }

    [Column("fingerprint_dispositivo")]
    [StringLength(128)]
    public string FingerprintDispositivo { get; set; } = null!;

    [Column("nombre_dispositivo")]
    [StringLength(100)]
    public string NombreDispositivo { get; set; } = null!;

    [Column("sistema_operativo")]
    [StringLength(60)]
    public string SistemaOperativo { get; set; } = null!;

    [Column("navegador")]
    [StringLength(60)]
    public string Navegador { get; set; } = null!;

    [Column("es_confiable")]
    public bool EsConfiable { get; set; }

    [Column("ultimo_acceso", TypeName = "datetime2(3)")]
    public DateTime UltimoAcceso { get; set; }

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
    [InverseProperty("DispositivosConfianzaLista")]
    public virtual Usuarios IdUsuarioNavigation { get; set; } = null!;

}
