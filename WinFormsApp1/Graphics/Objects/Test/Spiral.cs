using Nakov.TurtleGraphics;

namespace WinFormsApp1.Graphics.Objects;

public class Spiral : GraphicsObject
{
    protected override void DrawTurtle()
    {
        Turtle.PenColor = Color.Blue;
        Turtle.Delay = 20;

        for (int i = 0; i < 60; i++)
        {
            Turtle.Forward(i * 4);
            Turtle.Rotate(89);
        }
    }
}