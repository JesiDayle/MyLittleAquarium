using System;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace MyLittleAquarium
{
    public class Food
    {
        public Image Sprite { get; private set; }

        // Top-left position
        public double X { get; private set; }
        public double Y { get; private set; }

        // Center helpers (used by fish)
        public double CenterX => X + Sprite.Width / 2;
        public double CenterY => Y + Sprite.Height / 2;

        // Sinking behavior
        private double fallSpeed = 1.2;
        private bool hasLanded = false;

        public Food(double x, double y)
        {
            double size = 30;

            X = x - size / 2;
            Y = y - size / 2;

            string foodImagePath = "pack://application:,,,/Images/food.png";

            Sprite = new Image
            {
                Width = size,
                Height = size,
                Source = new BitmapImage(new Uri(foodImagePath, UriKind.Absolute))
            };

            Canvas.SetLeft(Sprite, X);
            Canvas.SetTop(Sprite, Y);
        }

        // Call this every timer tick
        public void Sink(double canvasHeight)
        {
            if (hasLanded) return;

            Y += fallSpeed;

            if (Y + Sprite.Height >= canvasHeight)
            {
                Y = canvasHeight - Sprite.Height;
                hasLanded = true;
            }

            Canvas.SetTop(Sprite, Y);
        }
    }
}
