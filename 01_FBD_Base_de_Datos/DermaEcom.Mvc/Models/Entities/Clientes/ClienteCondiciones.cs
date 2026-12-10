using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("cliente_condiciones", Schema = "clientes")]
public partial class ClienteCondiciones
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_cliente")]
    public long IdCliente { get; set; }

    [Column("ID_condicion_dermatologica")]
    public long IdCondicionDermatologica { get; set; }

    [Column("diagnosticada_por_medico")]
    public bool DiagnosticadaPorMedico { get; set; }

    [Column("notas_paciente")]
    [StringLength(255)]
    public string? NotasPaciente { get; set; }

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
    [InverseProperty("ClienteCondicionesLista")]
    public virtual Clientes IdClienteNavigation { get; set; } = null!;

    [ForeignKey("IdCondicionDermatologica")]
    [InverseProperty("ClienteCondicionesLista")]
    public virtual CondicionesDermatologicas IdCondicionDermatologicaNavigation { get; set; } = null!;

}
