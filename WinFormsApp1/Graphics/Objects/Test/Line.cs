using Nakov.TurtleGraphics;

namespace WinFormsApp1.Graphics.Objects;

public class Line : GraphicsObject
{
    protected override void DrawTurtle()
    {
        Turtle.Forward(1000);
    }
}