using FernandoRivera20251900154.Models;

namespace FernandoRivera20251900154.Services.App
{
    public interface IAiModelAppService
    {
        List<AiModel> GetAll();
        AiModel GetById(int id);
        AiModel Create(AiModel model);
        AiModel Update(int id, AiModel model);
        void Delete(int id);
    }
}
