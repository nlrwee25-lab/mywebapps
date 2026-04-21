using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    [BindProperty]
    public double Height { get; set; }

    [BindProperty]
    public double BaseA { get; set; }

    [BindProperty]
    public double TopA { get; set; }

    [BindProperty]
    public double BaseB { get; set; }

    [BindProperty]
    public double TopB { get; set; }

    [BindProperty]
    public int Layers { get; set; }

    public double Volume { get; set; }

    public void OnPost()
    {
        Volume = ComputeVolume();
    }

    private double ComputeVolume()
    {
        double dz = Height / Layers;
        double volume = 0;

        for (int i = 0; i < Layers; i++)
        {
            double z = i * dz;

            double a = BaseA + (TopA - BaseA) * (z / Height);
            double b = BaseB + (TopB - BaseB) * (z / Height);

            double area = Math.PI * a * b;

            volume += area * dz;
        }

        return volume;
    }
}