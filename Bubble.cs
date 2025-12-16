using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MyLittleAquarium
{
    // The Bubble class is used by RainbowBubbleBlower fish
    public class Bubble
    {
        public Ellipse Sprite { get; private set; }
        public double X { get; private set; }
        public double Y { get; private set; }

        private double riseRate = 0.5;
        private double decayRate = 0.02;

        public Bubble(double x, double y, Color color, int size = 10)
        {
            X = x - size / 2; // Center the bubble
            Y = y - size / 2;

            Sprite = new Ellipse
            {
                Width = size,
                Height = size,
                Fill = new SolidColorBrush(color),
                Stroke = new SolidColorBrush(Colors.White),
                StrokeThickness = 1,
                Opacity = 0.8
            };

            Canvas.SetLeft(Sprite, X);
            Canvas.SetTop(Sprite, Y);
        }

        public void Rise()
        {
            Y -= riseRate;
            Sprite.Opacity -= decayRate;

            Canvas.SetTop(Sprite, Y);
        }
    }
}
