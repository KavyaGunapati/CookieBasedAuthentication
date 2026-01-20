using Models.DTOs;

namespace Interfaces.IManager
{
    public interface ICategoryManager
    {
        Task<Result> AddCategoryAsync(CategoryDto category);
        Task<Result<IEnumerable<CategoryDto>>> GetAllCategoriesAsync();
        Task<Result<CategoryDto>> GetCategoryByIdAsync(int id);
        Task<Result> UpdateCategoryAsync(CategoryDto category);
        Task<Result> DeleteCategoryAsync(int id);
    }
}
