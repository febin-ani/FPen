using System.Windows.Media;

namespace FPen;

public class ColorItem
{
	public string Name { get; set; }

	public Color Color { get; set; }

	public string Hex { get; set; }

	public ColorItem(string name, Color color, string hex)
	{
		Name = name;
		Color = color;
		Hex = hex;
	}
}
