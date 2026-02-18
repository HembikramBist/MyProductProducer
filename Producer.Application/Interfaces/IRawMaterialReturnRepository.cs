using Producer.Core.Entities;

namespace Producer.Application.Interfaces;

public interface IRawMaterialReturnRepository
{
    RawMaterialReturn Add(RawMaterialReturn rmReturn);

    List<RawMaterialReturn> GetAll();
}