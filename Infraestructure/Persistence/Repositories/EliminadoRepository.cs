using Domain.Contracts.Persistence;
using Domain.Entities;
using Persistence.Base;
using Persistence.Context;

namespace Persistence.Repositories;

public class EliminadoRepository(AppDbContext db)
    : RepositoryGeneric<EliminadoEntity>(db), IEliminadoRepository
{
}
