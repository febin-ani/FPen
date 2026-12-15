using System.Collections.Generic;
using System.Windows;
using System.Windows.Ink;

namespace FPen;

public class ClearAllAction : IHistoryAction
{
	private readonly StrokeCollection _strokes;

	private readonly List<UIElement> _elements;

	private readonly int _stepNumberBefore;

	public ClearAllAction(StrokeCollection strokes, List<UIElement> elements, int stepNumberBefore)
	{
		_strokes = new StrokeCollection(strokes);
		_elements = new List<UIElement>(elements);
		_stepNumberBefore = stepNumberBefore;
	}

	public void Undo(DrawingSurfaceWindow surface)
	{
		surface.InkCanvas.Strokes.Add(_strokes);
		// Elements were collected top-most first; re-add in reverse to keep the original z-order.
		for (int i = _elements.Count - 1; i >= 0; i--)
		{
			if (!surface.ShapesCanvas.Children.Contains(_elements[i]))
			{
				surface.ShapesCanvas.Children.Add(_elements[i]);
			}
		}
		surface.Settings.NextStepNumber = _stepNumberBefore;
	}

	public void Redo(DrawingSurfaceWindow surface)
	{
		// Only remove what this action cleared: the shapes canvas also hosts the laser pointer,
		// which must survive (Children.Clear() used to delete it permanently).
		surface.InkCanvas.Strokes.Remove(new StrokeCollection(System.Linq.Enumerable.Where(_strokes, surface.InkCanvas.Strokes.Contains)));
		foreach (UIElement element in _elements)
		{
			surface.ShapesCanvas.Children.Remove(element);
		}
		surface.Settings.NextStepNumber = 1;
	}
}
