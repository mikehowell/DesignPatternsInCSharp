using System.Text;

namespace Builder;

public class Computer
{
    public string Cpu { get; set; }
    public string Ram { get; set; }
    public string Storage { get; set; }
    public string Graphics { get; set; }

    public override string ToString()
    {
        var result = new StringBuilder();
        if (!string.IsNullOrWhiteSpace(Cpu))
        {
            result.Append($"CPU: {Cpu}, ");
        }

        if (!string.IsNullOrWhiteSpace(Ram))
        {
            result.Append($"RAM: {Ram}, ");
        }

        if (!string.IsNullOrWhiteSpace(Storage))
        {
            result.Append($"Storage: {Storage}, ");
        }

        if (!string.IsNullOrWhiteSpace(Graphics))
        {
            result.Append($"Graphics: {Graphics}, ");
        }

        return result.ToString().TrimEnd().TrimEnd(',');
    }
}
