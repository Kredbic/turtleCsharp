using Nakov.TurtleGraphics;
using System;
using System.Drawing;
using System.Numerics;
using System.Reflection;
using System.Windows.Forms;
using WinFormsApp1.Graphics.Objects;
using Graphics = WinFormsApp1.Graphics;

namespace Turtle_Graphics_Example
{
    
    public partial class TurtleGraphicsDemoForm : Form
    {
        public TurtleGraphicsDemoForm()
        {
            InitializeComponent();
        }

        private void TurtleGraphicsDemoForm_Load(object sender, EventArgs e)
        {
            var types = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(Graphics.GraphicsObject)));

            int x = 15;
            int y = 18;
            int width = 104;
            int height = 54;
            int i = 0;
            
            Button showhide = new Button();
            
            foreach (var type in types)
            {
                Button button = new Button();
                button.Location = new Point(x, y);
                button.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
                button.Name = type.Name + "draw";
                button.Size = new Size(width, height);
                button.TabIndex = i;
                button.Text = type.Name;
                button.UseVisualStyleBackColor = true;
                button.Click += (sender, e) =>
                {
                    var instance = Activator.CreateInstance(type);
                    ((Graphics.GraphicsObject) instance!).Draw();
                    Turtle.ShowTurtle = true;
                    showhide.Text = "Hide turtle";
                };
                Controls.Add(button);
                
                i++;
                y += height + 10;
            }
            
            Button reset = new Button();
            reset.Location = new Point(x, y);
            reset.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            reset.Name = "reset";
            reset.Size = new Size(width, height);
            reset.TabIndex = i;
            reset.Text = "Reset turtle";
            reset.UseVisualStyleBackColor = true;
            reset.Click += (sender, e) =>
            {
                Turtle.Reset();
            };
            Controls.Add(reset);
                
            i++;
            y += height + 10;
            
            showhide.Location = new Point(x, y);
            showhide.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            showhide.Name = "show hide";
            showhide.Size = new Size(width, height);
            showhide.TabIndex = i;
            showhide.Text = "Show turtle";
            showhide.UseVisualStyleBackColor = true;
            showhide.Click += (sender, e) =>
            {
                if (Turtle.ShowTurtle)
                {
                    showhide.Text = "Show turtle";
                    Turtle.ShowTurtle = false;
                }
                else
                {
                    showhide.Text = "Hide turtle";
                    Turtle.ShowTurtle = true;
                }
            };
            Controls.Add(showhide);
        }
    }
}