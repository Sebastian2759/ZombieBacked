using AutoMapper;
using System.Reflection;

namespace Adapters.Mapper;

/// <summary>
/// Perfil genérico de AutoMapper por convención de nombres.
///
/// Regla: todo tipo en Domain (Entity / QueryModel) se mapea automáticamente
/// hacia cualquier Dto de Application cuyo nombre empiece con el nombre base.
///
/// Ejemplo automático:
///   ProductEntity          → ProductDetailDto, ProductListDto
///   ProductListItemQueryModel → ProductListDto
///
/// Al agregar una nueva entidad + Dto solo cumple la convención de nombres;
/// no hace falta tocar este archivo.
/// </summary>
public sealed class AutoConventionProfile : Profile
{
    public AutoConventionProfile()
    {
        var domainTypes = Assembly.Load("Domain")
            .GetExportedTypes()
            .Where(t => t.IsClass && !t.IsAbstract)
            .ToList();

        var dtoTypes = Assembly.Load("Application")
            .GetExportedTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith("Dto"))
            .ToList();

        foreach (var source in domainTypes)
        {
            // Extrae el nombre base quitando sufijos de infraestructura
            var baseName = source.Name
                .Replace("Entity", string.Empty)
                .Replace("QueryModel", string.Empty)
                .Replace("ListItem", string.Empty);

            // Busca todos los Dto cuyo nombre empiece con ese nombre base
            var matchingDtos = dtoTypes
                .Where(d => d.Name.StartsWith(baseName, StringComparison.OrdinalIgnoreCase));

            foreach (var dest in matchingDtos)
            {
                CreateMap(source, dest);
            }
        }
    }
}
