using System.Windows.Media;

namespace FPen;

public class DrawingSettings
{
	public ToolMode CurrentTool { get; set; }

	public BoardMode CurrentBoard { get; set; }

	public Color CurrentColor { get; set; }

	public double StrokeThickness { get; set; }

	public bool IsInkVisible { get; set; }

	public int NextStepNumber { get; set; }

	public DrawingSettings()
	{
		CurrentTool = ToolMode.Cursor;
		CurrentBoard = BoardMode.Transparent;
		CurrentColor = Color.FromRgb(byte.MaxValue, 45, 85);
		StrokeThickness = 5.0;
		IsInkVisible = true;
		NextStepNumber = 1;
	}
}
