using Nakov.TurtleGraphics;

namespace WinFormsApp1.Graphics.Objects;

public class Flower : GraphicsObject
{
    
    void DrawCircle(int radius)
    {
        for (int i = 0; i < 360; i++)
        {
            Turtle.Forward((float) (2 * Math.PI * radius / 360));
            Turtle.Rotate(1);
        }
    }
    
    protected override void DrawTurtle()
    {
        Turtle.PenColor = Color.Pink;
        Turtle.Delay = 5;

        for (int i = 0; i < 36; i++)
        {
            DrawCircle(80);
            Turtle.Rotate(10);
        }
    }
}