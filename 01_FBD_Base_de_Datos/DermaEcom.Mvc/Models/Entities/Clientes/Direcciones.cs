using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DermaEcom.Mvc.Models.Entities;

[Table("direcciones", Schema = "clientes")]
public partial class Direcciones
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("ID_cliente")]
    public long IdCliente { get; set; }

    [Column("alias_direccion")]
    [StringLength(50)]
    public string AliasDireccion { get; set; } = null!;

    [Column("calle")]
    [StringLength(120)]
    public string Calle { get; set; } = null!;

    [Column("numero_exterior")]
    [StringLength(20)]
    public string NumeroExterior { get; set; } = null!;

    [Column("numero_interior")]
    [StringLength(20)]
    public string? NumeroInterior { get; set; }

    [Column("colonia")]
    [StringLength(100)]
    public string Colonia { get; set; } = null!;

    [Column("codigo_postal")]
    [StringLength(10)]
    public string CodigoPostal { get; set; } = null!;

    [Column("municipio_alcaldia")]
    [StringLength(100)]
    public string MunicipioAlcaldia { get; set; } = null!;

    [Column("estado")]
    [StringLength(80)]
    public string Estado { get; set; } = null!;

    [Column("pais")]
    [StringLength(60)]
    public string Pais { get; set; } = null!;

    [Column("referencias")]
    [StringLength(255)]
    public string? Referencias { get; set; }

    [Column("es_predeterminada_envio")]
    public bool EsPredeterminadaEnvio { get; set; }

    [Column("es_predeterminada_facturacion")]
    public bool EsPredeterminadaFacturacion { get; set; }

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
    [InverseProperty("DireccionesLista")]
    public virtual Clientes IdClienteNavigation { get; set; } = null!;

    [InverseProperty("IdDireccionEntregaNavigation")]
    public virtual ICollection<SuscripcionesCliente> SuscripcionesClienteLista { get; set; } = new List<SuscripcionesCliente>();

    [InverseProperty("IdDireccionEnvioNavigation")]
    public virtual ICollection<Ordenes> OrdenesDireccionEnvio { get; set; } = new List<Ordenes>();

    [InverseProperty("IdDireccionFacturacionNavigation")]
    public virtual ICollection<Ordenes> OrdenesDireccionFacturacion { get; set; } = new List<Ordenes>();

}
