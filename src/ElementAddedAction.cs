using System.Windows;

namespace FPen;

public class ElementAddedAction : IHistoryAction
{
	private readonly UIElement _element;

	public ElementAddedAction(UIElement element)
	{
		_element = element;
	}

	public void Undo(DrawingSurfaceWindow surface)
	{
		surface.ShapesCanvas.Children.Remove(_element);
		// Undoing the most recent step badge gives its number back, so the next stamp reuses it.
		if (_element is FrameworkElement fe && fe.Tag is int step && step == surface.Settings.NextStepNumber - 1)
		{
			surface.Settings.NextStepNumber = step;
		}
	}

	public void Redo(DrawingSurfaceWindow surface)
	{
		surface.ShapesCanvas.Children.Add(_element);
		if (_element is FrameworkElement fe && fe.Tag is int step && step >= surface.Settings.NextStepNumber)
		{
			surface.Settings.NextStepNumber = step + 1;
		}
	}
}
