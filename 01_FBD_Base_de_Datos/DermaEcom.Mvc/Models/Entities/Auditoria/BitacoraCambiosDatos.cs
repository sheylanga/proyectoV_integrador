using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("bitacora_cambios_datos", Schema = "auditoria")]
public partial class BitacoraCambiosDatos
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("nombre_tabla")]
    [StringLength(100)]
    public string NombreTabla { get; set; } = null!;

    [Column("id_registro_afectado")]
    public long IdRegistroAfectado { get; set; }

    [Column("tipo_operacion")]
    [StringLength(15)]
    public string TipoOperacion { get; set; } = null!;

    [Column("valores_anteriores_json")]
    public string? ValoresAnterioresJson { get; set; }

    [Column("valores_nuevos_json")]
    public string ValoresNuevosJson { get; set; } = null!;

    [Column("motivo_cambio")]
    [StringLength(250)]
    public string? MotivoCambio { get; set; }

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

    [ForeignKey("CreadoPor")]
    [InverseProperty("BitacoraCambiosDatosLista")]
    public virtual Usuarios CreadoPorNavigation { get; set; } = null!;

}
