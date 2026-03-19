using Nakov.TurtleGraphics;

namespace WinFormsApp1.Graphics.Objects;

public class Star : GraphicsObject
{
    protected override void DrawTurtle()
    {
        Turtle.PenColor = Color.Gold;
        Turtle.Delay = 30;

        for (int i = 0; i < 36; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                Turtle.Forward(100);
                Turtle.Rotate(144);
            }
            Turtle.Rotate(10);
        }
    }
}