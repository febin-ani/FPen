using System.Windows;

namespace FPen;

public class ElementErasedAction : IHistoryAction
{
	private readonly UIElement _element;

	public ElementErasedAction(UIElement element)
	{
		_element = element;
	}

	public void Undo(DrawingSurfaceWindow surface)
	{
		surface.ShapesCanvas.Children.Add(_element);
	}

	public void Redo(DrawingSurfaceWindow surface)
	{
		surface.ShapesCanvas.Children.Remove(_element);
	}
}
