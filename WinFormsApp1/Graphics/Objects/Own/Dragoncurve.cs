using Nakov.TurtleGraphics;

namespace WinFormsApp1.Graphics.Objects.Own;

public class DragonCurve : GraphicsObject
{
    protected override void DrawTurtle()
    {
        Turtle.Delay = 5;
        
        Color[] colors =
        {
            Color.Cyan,
            Color.DeepSkyBlue,
            Color.MediumPurple,
            Color.HotPink,
            Color.Lime,
            Color.Gold
        };
        
        var turns = BuildTurnSequence(12);

        for (int i = 0; i < turns.Count; i++)
        {
            Turtle.PenColor = colors[i % colors.Length];
            Turtle.Rotate(turns[i] * 90);
            Turtle.Forward(8);
        }
        
        foreach (int turn in turns)
        {
            Turtle.Rotate(turn * 90); // +90 = left, -90 = right
            Turtle.Forward(8);
        }
    }

    private static List<int> BuildTurnSequence(int n)
    {
        var turns = new List<int> { 1 };

        for (int i = 1; i < n; i++)
        {
            var copy = new List<int>(turns);
            turns.Add(1);
            for (int j = copy.Count - 1; j >= 0; j--)
                turns.Add(-copy[j]);
        }

        return turns;
    }
}