using Nakov.TurtleGraphics;

namespace WinFormsApp1.Graphics.Objects;

public class Chaos : GraphicsObject
{
    protected override void DrawTurtle()
    {
        Turtle.Delay = 5;

        for (int i = 0; i < 120; i++)
        {
            Turtle.PenColor = Color.FromArgb(i * 2 % 255, i * 5 % 255, i * 3 % 255);
            Turtle.Forward(i * 2);
            Turtle.Rotate(121);
        }
    }
}