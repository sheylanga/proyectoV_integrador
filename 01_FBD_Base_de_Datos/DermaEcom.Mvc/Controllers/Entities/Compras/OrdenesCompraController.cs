using DermaEcom.Mvc.Controllers.Base;
using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Models.Entities;
using DermaEcom.Mvc.Services;

namespace DermaEcom.Mvc.Controllers.Entities;

public sealed class OrdenesCompraController(DermaEcomDbContext db, AuditService audit)
    : EntityCrudControllerBase<OrdenesCompra>(db, audit);
