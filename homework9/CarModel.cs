public class CarModel
{
    // Keep property name `model` to match usage in Program.cs
    public string model { get; }

    public CarModel(string model)
    {
        this.model = model ?? string.Empty;
    }
}
