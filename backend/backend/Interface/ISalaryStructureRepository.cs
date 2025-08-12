using backend.DTO;

namespace backend.Interface
{
    public interface ISalaryStructureRepository
    {
        Task<int> AssignSalaryStructure(SalaryStructureDto dto);
        Task<SalaryStructureDto> GetCurrentSalaryStructure(int empId);
    }
}
