using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Microsoft.VisualBasic;

namespace MyLittleAquarium
{
    public partial class MainWindow : Window
    {
        private List<Fish> fishes = new();
        private List<Food> foods = new();
        private List<Decoration> decorations = new();

        private DispatcherTimer timer = new();
        private Random rand = new();

        private string selectedDecorationType = null;
        private int selectedDecorationVariant = 0;

        public MainWindow()
        {
            InitializeComponent();

            // Ask for child name
            string childName = Interaction.InputBox(
                "Hello! What is your name?",
                "Welcome",
                "My Aquarium"
            );

            if (!string.IsNullOrWhiteSpace(childName))
                WelcomeText.Text = $"{childName}'s Tank - Click to drop food!";

            // Timer
            timer.Interval = TimeSpan.FromMilliseconds(50);
            timer.Tick += Timer_Tick;
            timer.Start();

            // Events
            AquariumCanvas.MouseLeftButtonDown += AquariumCanvas_MouseLeftButtonDown;
            AddFishButton.Click += AddFishButton_Click;

            // Decoration menus
            HookMenuEvents(SeaweedMenu, AddSeaweed_Click);
            HookMenuEvents(CoralMenu, AddCoral_Click);
            HookMenuEvents(TreasureMenu, AddTreasure_Click);
            HookMenuEvents(MermaidMenu, AddMermaid_Click);

            AddSeaweedButton.Click += (s, e) => OpenMenu(SeaweedMenu, AddSeaweedButton);
            AddCoralButton.Click += (s, e) => OpenMenu(CoralMenu, AddCoralButton);
            AddTreasureButton.Click += (s, e) => OpenMenu(TreasureMenu, AddTreasureButton);
            AddMermaidButton.Click += (s, e) => OpenMenu(MermaidMenu, AddMermaidButton);
        }

        // MAIN LOOP
        private void Timer_Tick(object sender, EventArgs e)
        {
            var foodsToRemove = new List<Food>();

            // 1️⃣ Sink food
            foreach (var food in foods)
            {
                food.Sink(AquariumCanvas.ActualHeight);
            }

            // 2️⃣ Move fish
            foreach (var fish in fishes)
            {
                Food nearestFood = null;
                double minDist = double.MaxValue;
                double sightRadius = 250;

                foreach (var food in foods)
                {
                    double d = Distance(fish, food);
                    if (d < minDist)
                    {
                        minDist = d;
                        nearestFood = food;
                    }
                }

                if (nearestFood != null && minDist <= sightRadius)
                {
                    fish.MoveToward(
                        nearestFood.CenterX,
                        nearestFood.CenterY,
                        AquariumCanvas.ActualWidth,
                        AquariumCanvas.ActualHeight,
                        speed: 3
                    );

                    if (minDist < 25)
                    {
                        fish.Eat();
                        foodsToRemove.Add(nearestFood);
                    }
                }
                else
                {
                    fish.Move(
                        AquariumCanvas.ActualWidth,
                        AquariumCanvas.ActualHeight
                    );
                }

                fish.AvoidOthers(fishes);

                if (fish is RainbowBubbleBlower rbb)
                    rbb.UpdateBubbles();
            }

            // Remove eaten food
            foreach (var food in foodsToRemove)
            {
                AquariumCanvas.Children.Remove(food.Sprite);
                foods.Remove(food);
            }
        }

        // Add Fish
        private void AddFishButton_Click(object sender, RoutedEventArgs e)
        {
            double x = rand.NextDouble() * (AquariumCanvas.ActualWidth - 200);
            double y = rand.NextDouble() * (AquariumCanvas.ActualHeight - 100);

            Fish fish;

            if (rand.NextDouble() < 0.15)
            {
                fish = new RainbowBubbleBlower(x, y, AquariumCanvas);
            }
            else
            {
                string[] species =
                {
                    "Goldfish",
                    "Guppy",
                    "Betta",
                    "Clownfish",
                    "NeonTetra",
                    "Shrimp"
                };

                fish = new Fish(species[rand.Next(species.Length)], x, y);
            }

            AquariumCanvas.Children.Add(fish.Sprite);
            Panel.SetZIndex(fish.Sprite, 2);
            fishes.Add(fish);
        }

        // Drop Food OR Place Decoration
        private void AquariumCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var pos = e.GetPosition(AquariumCanvas);

            if (!string.IsNullOrEmpty(selectedDecorationType))
            {
                var deco = new Decoration(
                    selectedDecorationType,
                    selectedDecorationVariant,
                    pos.X,
                    pos.Y,
                    AquariumCanvas
                );

                decorations.Add(deco);
                AquariumCanvas.Children.Add(deco.Sprite);
                EnableDragging(deco);

                selectedDecorationType = null;
                return;
            }

            var food = new Food(pos.X, pos.Y);
            AquariumCanvas.Children.Add(food.Sprite);
            foods.Add(food);
        }

        // Drag Decorations
        private void EnableDragging(Decoration deco)
        {
            deco.Sprite.MouseLeftButtonDown += (s, e) =>
            {
                deco.IsDragging = true;
                var m = e.GetPosition(AquariumCanvas);
                deco.OffsetX = m.X - deco.X;
                deco.OffsetY = m.Y - deco.Y;
                deco.Sprite.CaptureMouse();
            };

            deco.Sprite.MouseLeftButtonUp += (s, e) =>
            {
                deco.IsDragging = false;
                deco.Sprite.ReleaseMouseCapture();
            };

            deco.Sprite.MouseMove += (s, e) =>
            {
                if (deco.IsDragging)
                {
                    var m = e.GetPosition(AquariumCanvas);
                    deco.X = m.X - deco.OffsetX;
                    deco.Y = m.Y - deco.OffsetY;
                    Canvas.SetLeft(deco.Sprite, deco.X);
                    Canvas.SetTop(deco.Sprite, deco.Y);
                }
            };
        }

        // Menu Helpers
        private void HookMenuEvents(ContextMenu menu, RoutedEventHandler handler)
        {
            foreach (var item in menu.Items)
                if (item is MenuItem mi)
                    mi.Click += handler;
        }

        private void OpenMenu(ContextMenu menu, Button button)
        {
            menu.PlacementTarget = button;
            menu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
            menu.IsOpen = true;
        }

        // 🌿 Decoration Selection
        private void AddSeaweed_Click(object sender, RoutedEventArgs e)
        {
            selectedDecorationType = "Seaweed";
            selectedDecorationVariant = int.Parse(((MenuItem)sender).Tag.ToString());
        }

        private void AddCoral_Click(object sender, RoutedEventArgs e)
        {
            selectedDecorationType = "Coral";
            selectedDecorationVariant = int.Parse(((MenuItem)sender).Tag.ToString());
        }

        private void AddTreasure_Click(object sender, RoutedEventArgs e)
        {
            selectedDecorationType = "Treasure";
            selectedDecorationVariant = int.Parse(((MenuItem)sender).Tag.ToString());
        }

        private void AddMermaid_Click(object sender, RoutedEventArgs e)
        {
            selectedDecorationType = "Mermaid";
            selectedDecorationVariant = int.Parse(((MenuItem)sender).Tag.ToString());
        }

        // Distance helper
        private double Distance(Fish fish, Food food)
        {
            double fx = fish.X + fish.Sprite.Width / 2;
            double fy = fish.Y + fish.Sprite.Height / 2;
            double fx2 = food.CenterX;
            double fy2 = food.CenterY;

            double dx = fx - fx2;
            double dy = fy - fy2;

            return Math.Sqrt(dx * dx + dy * dy);
        }
    }
}
