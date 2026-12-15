using System.Windows.Ink;

namespace FPen;

public class StrokeAddedAction : IHistoryAction
{
	private readonly Stroke _stroke;

	public StrokeAddedAction(Stroke stroke)
	{
		_stroke = stroke;
	}

	public void Undo(DrawingSurfaceWindow surface)
	{
		surface.InkCanvas.Strokes.Remove(_stroke);
	}

	public void Redo(DrawingSurfaceWindow surface)
	{
		surface.InkCanvas.Strokes.Add(_stroke);
	}
}
