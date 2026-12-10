using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("afiliados_influencers", Schema = "ventas")]
public partial class AfiliadosInfluencers
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("codigo_afiliado")]
    [StringLength(30)]
    public string CodigoAfiliado { get; set; } = null!;

    [Column("ID_usuario")]
    public long IdUsuario { get; set; }

    [Column("nombre_canal_red_social")]
    [StringLength(100)]
    public string NombreCanalRedSocial { get; set; } = null!;

    [Column("porcentaje_comision", TypeName = "decimal(5, 2)")]
    public decimal PorcentajeComision { get; set; }

    [Column("clabe_interbancaria")]
    [StringLength(18)]
    [Unicode(false)]
    public string ClabeInterbancaria { get; set; } = null!;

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
    [InverseProperty("AfiliadosInfluencersLista")]
    public virtual Usuarios IdUsuarioNavigation { get; set; } = null!;

    [InverseProperty("IdAfiliadoNavigation")]
    public virtual ICollection<ComisionesAfiliados> ComisionesAfiliadosLista { get; set; } = new List<ComisionesAfiliados>();

}
