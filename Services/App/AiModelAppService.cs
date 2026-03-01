using FernandoRivera20251900154.Models;
using FernandoRivera20251900154.Services.Domain;

namespace FernandoRivera20251900154.Services.App
{
    public class AiModelAppService : IAiModelAppService
    {
        private readonly IAiModelDomainService _domainService; // Singleton porque almacena los datos en memoria, y si no, se perderían si se crea otro dominio

        private List<AiModel> _models = new List<AiModel>
        {
            new AiModel { Id = 1, Name = "Llama 2", ParametersInBillions = 7, Quantization = "FP16", SupportsOllama = true, HuggingFaceRepo = "meta-llama/Llama-2-7b-hf" },
            new AiModel { Id = 2, Name = "Mistral 7B", ParametersInBillions = 7, Quantization = "Q4_K_M", SupportsOllama = true, HuggingFaceRepo = "mistralai/Mistral-7B-v0.1" },
            // Mi fav
            new AiModel { Id = 3, Name = "Gemma", ParametersInBillions = 2, Quantization = "Q8_0", SupportsOllama = true, HuggingFaceRepo = "google/gemma-2b" },
            new AiModel { Id = 4, Name = "Falcon", ParametersInBillions = 40, Quantization = "FP16", SupportsOllama = false, HuggingFaceRepo = "tiiuae/falcon-40b" },
            new AiModel { Id = 5, Name = "Phi-2", ParametersInBillions = 2.7, Quantization = "Q4_0", SupportsOllama = true, HuggingFaceRepo = "microsoft/phi-2" }
        };

        public AiModelAppService(IAiModelDomainService domainService)
        {
            _domainService = domainService;
        }

        public List<AiModel> GetAll()
        {
            return _models;
        }

        public AiModel GetById(int id)
        {
            var model = _models.FirstOrDefault(x => x.Id == id);
            if (model == null)
                throw new KeyNotFoundException("Modelo no encontrado.");
            return model;
        }

        public AiModel Create(AiModel model)
        {
            _domainService.Validate(model);

            model.Id = _models.Max(x => x.Id) + 1;
            _models.Add(model);
            return model;
        }

        public AiModel Update(int id, AiModel updatedModel)
        {
            var existing = GetById(id);

            _domainService.Validate(updatedModel);

            existing.Name = updatedModel.Name;
            existing.ParametersInBillions = updatedModel.ParametersInBillions;
            existing.Quantization = updatedModel.Quantization;
            existing.SupportsOllama = updatedModel.SupportsOllama;
            existing.HuggingFaceRepo = updatedModel.HuggingFaceRepo;

            return existing;
        }

        public void Delete(int id)
        {
            var model = GetById(id);
            _models.Remove(model);
        }
    }
}
