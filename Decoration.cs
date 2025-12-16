using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace MyLittleAquarium
{
    public class Decoration
    {
        public string Type { get; set; }       // "Seaweed", "Coral", "Treasure", "Mermaid"
        public int Variant { get; set; }       // 0, 1, 2… depending on drop-down selection
        public Image Sprite { get; set; }      
        public double X { get; set; }
        public double Y { get; set; }

        // Dragging support
        public bool IsDragging { get; set; } = false;
        public double OffsetX { get; set; }
        public double OffsetY { get; set; }

        // Coral bubble support
        private List<Bubble> bubbles = new();
        private DispatcherTimer bubbleTimer;
        private Canvas parentCanvas;
        private Random rand = new();

        public Decoration(string type, int variant, double x, double y, Canvas canvas = null)
        {
            Type = type;
            Variant = variant;
            X = x;
            Y = y;
            parentCanvas = canvas;

            string imagePath = GetImagePath(type, variant);

            Sprite = new Image
            {
                Source = new BitmapImage(new Uri(imagePath, UriKind.Relative))
            };

            // Set size based on type and variant
            SetSize(type, variant);

            // Center placement
            Canvas.SetLeft(Sprite, X - Sprite.Width / 2);
            Canvas.SetTop(Sprite, Y - Sprite.Height / 2);

            // Ensure decorations are behind fish
            Panel.SetZIndex(Sprite, 1);

            // Sway animation for seaweed, coral, mermaid
            if (type.ToLower() == "seaweed" || type.ToLower() == "coral" || type.ToLower() == "mermaid")
                AddSwayAnimation();

            // Bubble animation only for coral
            if (type.ToLower() == "coral" && canvas != null)
            {
                bubbleTimer = new DispatcherTimer
                {
                    Interval = TimeSpan.FromMilliseconds(500)
                };
                bubbleTimer.Tick += (s, e) => SpawnBubble();
                bubbleTimer.Start();
            }
        }

        private string GetImagePath(string type, int variant)
        {
            return type.ToLower() switch
            {
                "seaweed" => $"Images/seaweed{variant + 1}.png",
                "coral" => $"Images/coral{variant + 1}.png",
                "treasure" => $"Images/treasure{variant + 1}.png",
                "mermaid" => $"Images/mermaid{variant + 1}.png",
                _ => "Images/default.png"
            };
        }

        private void SetSize(string type, int variant)
        {
            switch (type.ToLower())
            {
                case "seaweed":
                    Sprite.Width = 120;
                    Sprite.Height = 240;
                    break;
                case "coral":
                    Sprite.Width = 180;
                    Sprite.Height = 80;
                    break;
                case "mermaid":
                    Sprite.Width = 150;
                    Sprite.Height = 200;
                    break;
                case "treasure":
                    // Default treasure size
                    Sprite.Width = 65;
                    Sprite.Height = 65;

                    // Adjust specific variants
                    switch (variant)
                    {
                        case 0: // Treasure 1 double size (130x130)
                            Sprite.Width *= 2; 
                            Sprite.Height *= 2;  
                            break;
                        case 1: // Treasure 2 — +40% (≈91x91)
                            Sprite.Width *= 4.5;  
                            Sprite.Height *= 4.5; 
                            break;
                        case 2: // Treasure 3 — +40% (≈91x91)
                            Sprite.Width *= 5.5;  
                            Sprite.Height *= 5.5; 
                            // Treasure 4+ stays default (65x65)
                            break;
                    }
                    break;
                default:
                    Sprite.Width = 100;
                    Sprite.Height = 100;
                    break;
            }
        }


        private void AddSwayAnimation()
        {
            RotateTransform rotate = new RotateTransform(0, Sprite.Width / 2, Sprite.Height);
            Sprite.RenderTransform = rotate;

            DoubleAnimation sway = new DoubleAnimation
            {
                From = -5,
                To = 5,
                Duration = TimeSpan.FromSeconds(2),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            rotate.BeginAnimation(RotateTransform.AngleProperty, sway);
        }

        private void SpawnBubble()
        {
            if (parentCanvas == null) return;

            double spawnX = Canvas.GetLeft(Sprite) + Sprite.Width / 2;
            double spawnY = Canvas.GetTop(Sprite);

            Bubble bubble = new Bubble(spawnX, spawnY, Colors.LightBlue, rand.Next(6, 12));
            parentCanvas.Children.Add(bubble.Sprite);
            bubbles.Add(bubble);

            // Animate the bubble rising
            DoubleAnimation riseAnim = new DoubleAnimation
            {
                From = spawnY,
                To = spawnY - 100 - rand.Next(0, 50),
                Duration = TimeSpan.FromSeconds(2 + rand.NextDouble()),
                FillBehavior = FillBehavior.Stop
            };
            riseAnim.Completed += (s, e) =>
            {
                parentCanvas.Children.Remove(bubble.Sprite);
                bubbles.Remove(bubble);
            };
            bubble.Sprite.BeginAnimation(Canvas.TopProperty, riseAnim);
        }
    }
}
