namespace FPen;

public interface IHistoryAction
{
	void Undo(DrawingSurfaceWindow surface);

	void Redo(DrawingSurfaceWindow surface);
}
