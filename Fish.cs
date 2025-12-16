using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace MyLittleAquarium
{
    public class Fish
    {
        public string Species { get; set; }
        public double Energy { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public Image Sprite { get; set; }

        protected double dx;
        protected double dy;
        protected Random rand = new Random();
        private double directionChangeTimer = 0;

        public int FeedCount { get; private set; } = 0;
        public int GrowthStage { get; private set; } = 0;

        protected const int TinyStage = 0;
        protected const int MediumStage = 1;
        protected const int BigStage = 2;

        private static readonly Dictionary<string, string> speciesImages = new()
        {
            { "goldfish", "Images/goldfish.png" },
            { "guppy", "Images/guppy.png" },
            { "rainbow bubble blower", "Images/rainbowfish.png" },
            { "betta", "Images/betta.png" },
            { "clownfish", "Images/clownfish.png" },
            { "neontetra", "Images/neontetra.png" },
            { "shrimp", "Images/shrimp.png" }
        };

        public Fish(string species, double x, double y)
        {
            Species = species;
            X = x;
            Y = y;
            Energy = 50;

            string key = species.ToLower();
            string imagePath = speciesImages.ContainsKey(key)
                ? speciesImages[key]
                : "Images/default_fish.png";

            Sprite = new Image
            {
                Width = 150,
                Height = 75,
                Source = new BitmapImage(new Uri(imagePath, UriKind.Relative)),
                RenderTransformOrigin = new System.Windows.Point(0.5, 0.5),
                RenderTransform = new ScaleTransform(1, 1)
            };

            Canvas.SetLeft(Sprite, X);
            Canvas.SetTop(Sprite, Y);

            dx = rand.NextDouble() * 2 - 1;
            dy = rand.NextDouble() * 2 - 1;
        }

        // Idle swim with edge bounce
        public virtual void Move(double canvasWidth, double canvasHeight)
        {
            directionChangeTimer += 0.05;

            if (directionChangeTimer >= 1.5)
            {
                dx += (rand.NextDouble() - 0.5) * 0.2;
                dy += (rand.NextDouble() - 0.5) * 0.2;
                directionChangeTimer = 0;
            }

            double speed = Math.Sqrt(dx * dx + dy * dy);
            if (speed > 2)
            {
                dx /= speed / 2;
                dy /= speed / 2;
            }

            X += dx;
            Y += dy;

            // Bounce cleanly at edges
            if (X <= 0) { X = 0; dx = Math.Abs(dx); }
            if (X + Sprite.Width >= canvasWidth) { X = canvasWidth - Sprite.Width; dx = -Math.Abs(dx); }
            if (Y <= 0) { Y = 0; dy = Math.Abs(dy); }
            if (Y + Sprite.Height >= canvasHeight) { Y = canvasHeight - Sprite.Height; dy = -Math.Abs(dy); }

            Sprite.RenderTransform = new ScaleTransform(dx >= 0 ? 1 : -1, 1);

            Canvas.SetLeft(Sprite, X);
            Canvas.SetTop(Sprite, Y);
        }

        // Food targeting (no jitter near food)
        public void MoveToward(double targetX, double targetY, double canvasWidth, double canvasHeight, double speed = 3)
        {
            double cx = X + Sprite.Width / 2;
            double cy = Y + Sprite.Height / 2;

            double dxTarget = targetX - cx;
            double dyTarget = targetY - cy;
            double dist = Math.Sqrt(dxTarget * dxTarget + dyTarget * dyTarget);

            if (dist > 1)
            {
                dx = dx * 0.4 + (dxTarget / dist) * speed * 0.6;
                dy = dy * 0.4 + (dyTarget / dist) * speed * 0.6;
            }

            Move(canvasWidth, canvasHeight);
        }

        // Avoid overlapping fish
        public void AvoidOthers(List<Fish> allFish)
        {
            foreach (var other in allFish)
            {
                if (other == this) continue;

                double dxO = X - other.X;
                double dyO = Y - other.Y;
                double dist = Math.Sqrt(dxO * dxO + dyO * dyO);

                if (dist < 40 && dist > 0)
                {
                    X += dxO / dist;
                    Y += dyO / dist;
                }
            }
        }

        // Eating + growth
        public virtual void Eat()
        {
            Energy += 10;
            FeedCount++;

            if (FeedCount % 3 == 0)
                TryGrow();
        }

        private void TryGrow()
        {
            if (GrowthStage >= BigStage)
                return;

            GrowthStage++;

            double scale = GrowthStage switch
            {
                MediumStage => 1.15,
                BigStage => 1.3,
                _ => 1
            };

            if (Sprite.RenderTransform is ScaleTransform t)
            {
                t.BeginAnimation(ScaleTransform.ScaleXProperty,
                    new DoubleAnimation(scale, TimeSpan.FromMilliseconds(300)));
                t.BeginAnimation(ScaleTransform.ScaleYProperty,
                    new DoubleAnimation(scale, TimeSpan.FromMilliseconds(300)));
            }
        }
    }

    // Special fish
    public class RainbowBubbleBlower : Fish
    {
        private readonly List<Bubble> bubbles = new();
        private readonly Canvas canvas;
        private int bubbleTimer = 0;

        public RainbowBubbleBlower(double x, double y, Canvas aquariumCanvas)
            : base("Rainbow Bubble Blower", x, y)
        {
            canvas = aquariumCanvas;
        }

        public override void Eat()
        {
            base.Eat();
            bubbleTimer = 0;
        }

        public void UpdateBubbles()
        {
            bubbleTimer++;

            if (bubbleTimer % 10 == 0)
            {
                Bubble b = new Bubble(X + Sprite.Width / 2, Y, Colors.Aqua, 10);
                canvas.Children.Add(b.Sprite);
                bubbles.Add(b);
            }
        }
    }
}
