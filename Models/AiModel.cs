
namespace FernandoRivera20251900154.Models
{
    public class AiModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double ParametersInBillions { get; set; }
        public string Quantization { get; set; } // Ej: FP16, Q4_K_M, Q8_0
        public bool SupportsOllama { get; set; }
        public string HuggingFaceRepo { get; set; }
    }
}
