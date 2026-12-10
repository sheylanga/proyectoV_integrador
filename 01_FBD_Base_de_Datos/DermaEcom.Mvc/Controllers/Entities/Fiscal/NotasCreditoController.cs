using DermaEcom.Mvc.Controllers.Base;
using DermaEcom.Mvc.Data;
using DermaEcom.Mvc.Models.Entities;
using DermaEcom.Mvc.Services;

namespace DermaEcom.Mvc.Controllers.Entities;

public sealed class NotasCreditoController(DermaEcomDbContext db, AuditService audit)
    : EntityCrudControllerBase<NotasCredito>(db, audit);
