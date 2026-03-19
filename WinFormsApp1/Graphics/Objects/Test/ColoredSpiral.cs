using Nakov.TurtleGraphics;

namespace WinFormsApp1.Graphics.Objects;

public class ColoredSpiral : GraphicsObject
{
    protected override void DrawTurtle()
    {
        Color[] colors = { Color.Red, Color.Blue, Color.Green, Color.Yellow, Color.Purple };

        Turtle.Delay = 10;

        for (int i = 0; i < 100; i++)
        {
            Turtle.PenColor = colors[i % colors.Length];
            Turtle.Forward(i * 3);
            Turtle.Rotate(91);
        }
    }
}