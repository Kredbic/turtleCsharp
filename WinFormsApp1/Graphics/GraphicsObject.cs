namespace WinFormsApp1.Graphics;

public abstract class GraphicsObject
{
    private static bool _currentlyDrawing;
    
    public void Draw()
    {
        if (!_currentlyDrawing)
        {
            _currentlyDrawing = true;
            DrawTurtle();
            _currentlyDrawing = false;
        }
        else
        {
            Console.WriteLine("CURRENTLY DRAWING!");
        }
    }

    protected abstract void DrawTurtle();
}