using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("metodos_pago_tokenizados", Schema = "clientes")]
public partial class MetodosPagoTokenizados
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_cliente")]
    public long IdCliente { get; set; }

    [Column("pasarela_emisor")]
    [StringLength(30)]
    public string PasarelaEmisor { get; set; } = null!;

    [Column("token_tarjeta_pasarela")]
    [StringLength(120)]
    public string TokenTarjetaPasarela { get; set; } = null!;

    [Column("marca_tarjeta")]
    [StringLength(30)]
    public string MarcaTarjeta { get; set; } = null!;

    [Column("ultimos_cuatro_digitos")]
    [StringLength(4)]
    [Unicode(false)]
    public string UltimosCuatroDigitos { get; set; } = null!;

    [Column("mes_expiracion")]
    public int MesExpiracion { get; set; }

    [Column("anio_expiracion")]
    public int AnioExpiracion { get; set; }

    [Column("titular_tarjeta_hash")]
    [StringLength(128)]
    public string TitularTarjetaHash { get; set; } = null!;

    [Column("es_predeterminada")]
    public bool EsPredeterminada { get; set; }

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
    [InverseProperty("MetodosPagoTokenizadosLista")]
    public virtual Clientes IdClienteNavigation { get; set; } = null!;

    [InverseProperty("IdMetodoTokenizadoNavigation")]
    public virtual ICollection<SuscripcionesCliente> SuscripcionesClienteLista { get; set; } = new List<SuscripcionesCliente>();

}
