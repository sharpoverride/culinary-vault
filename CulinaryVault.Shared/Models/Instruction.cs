namespace CulinaryVault.Shared.Models;

public class Instruction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int StepNumber { get; set; }
    public string Text { get; set; } = string.Empty;
}
