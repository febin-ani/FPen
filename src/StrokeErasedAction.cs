using System.Windows.Ink;

namespace FPen;

public class StrokeErasedAction : IHistoryAction
{
	private readonly Stroke _stroke;

	public StrokeErasedAction(Stroke stroke)
	{
		_stroke = stroke;
	}

	public void Undo(DrawingSurfaceWindow surface)
	{
		surface.InkCanvas.Strokes.Add(_stroke);
	}

	public void Redo(DrawingSurfaceWindow surface)
	{
		surface.InkCanvas.Strokes.Remove(_stroke);
	}
}
