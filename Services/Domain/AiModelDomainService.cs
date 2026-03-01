using FernandoRivera20251900154.Models;

namespace FernandoRivera20251900154.Services.Domain
{
    public class AiModelDomainService : IAiModelDomainService
    {
        public void Validate(AiModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Name))
                throw new ArgumentException("El nombre del modelo es obligatorio.");

            if (model.ParametersInBillions <= 0)
                throw new ArgumentException("Los parámetros deben ser mayores a 0.");

            if (string.IsNullOrWhiteSpace(model.Quantization))
                throw new ArgumentException("La cuantización es obligatoria.");

            if (string.IsNullOrWhiteSpace(model.HuggingFaceRepo))
                throw new ArgumentException("El repositorio de HuggingFace es obligatorio.");
        }
    }
}
