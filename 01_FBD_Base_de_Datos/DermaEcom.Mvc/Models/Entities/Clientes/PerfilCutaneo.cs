using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("perfil_cutaneo", Schema = "clientes")]
public partial class PerfilCutaneo
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_cliente")]
    public long IdCliente { get; set; }

    [Column("ID_tipo_piel")]
    public long IdTipoPiel { get; set; }

    [Column("sensibilidad_solar")]
    [StringLength(30)]
    public string SensibilidadSolar { get; set; } = null!;

    [Column("nivel_oleosidad")]
    [StringLength(20)]
    public string NivelOleosidad { get; set; } = null!;

    [Column("poros_dilatados")]
    public bool PorosDilatados { get; set; }

    [Column("propension_acne")]
    public bool PropensionAcne { get; set; }

    [Column("manchas_hiperpigmentacion")]
    public bool ManchasHiperpigmentacion { get; set; }

    [Column("lineas_expresion")]
    public bool LineasExpresion { get; set; }

    [Column("consentimiento_datos_sensibles")]
    public bool ConsentimientoDatosSensibles { get; set; }

    [Column("fecha_declaracion", TypeName = "datetime2(3)")]
    public DateTime FechaDeclaracion { get; set; }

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
    [InverseProperty("PerfilCutaneoLista")]
    public virtual Clientes IdClienteNavigation { get; set; } = null!;

    [ForeignKey("IdTipoPiel")]
    [InverseProperty("PerfilCutaneoLista")]
    public virtual TiposPiel IdTipoPielNavigation { get; set; } = null!;

}
