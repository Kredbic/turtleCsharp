using Nakov.TurtleGraphics;

namespace WinFormsApp1.Graphics.Objects;

public class TestObject : GraphicsObject
{
    protected override void DrawTurtle()
    {
        Turtle.Delay = 150;
        Turtle.PenSize = 8;

        // Draw a equilateral triangle
        Turtle.PenColor = Color.Green;
        Turtle.Rotate(30);
        Turtle.Forward(200);
        Turtle.Rotate(120);
        Turtle.Forward(200);
        Turtle.Rotate(120);
        Turtle.Forward(200);

        // Draw a line in the triangle
        Turtle.Rotate(-30);
        Turtle.PenUp();
        Turtle.Backward(50);
        Turtle.PenDown();
        Turtle.PenColor = Color.Blue;
        Turtle.Backward(100);
        Turtle.PenUp();
        Turtle.Forward(150);
        Turtle.PenDown();
        Turtle.Rotate(30);
    }
}