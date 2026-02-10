using System;
using System.Collections.Generic;

namespace ConsoleApp26
{
    internal class Program
    {
        public class AppConfig
        {
            private static AppConfig _instance;
            private Dictionary<string, string> settings;

            private AppConfig()
            {
                settings = new Dictionary<string, string>();
            }

            public static AppConfig Instance
            {
                get
                {
                    if (_instance == null)
                        _instance = new AppConfig();
                    return _instance;
                }
            }

            public void SetSetting(string key, string value)
            {
                settings[key] = value;
            }

            public string GetSetting(string key)
            {
                return settings.ContainsKey(key) ? settings[key] : "Not found";
            }
        }
        public interface IShape
        {
            void Draw();
        }

        public class Circle : IShape
        {
            public void Draw()
            {
                Console.WriteLine("Drawing a circle");
            }
        }

        public class Rectangle : IShape
        {
            public void Draw()
            {
                Console.WriteLine("Drawing a rectangle");
            }
        }

        public abstract class ShapeFactory
        {
            public abstract IShape CreateShape();
        }

        public class CircleFactory : ShapeFactory
        {
            public override IShape CreateShape()
            {
                return new Circle();
            }
        }

        public class RectangleFactory : ShapeFactory
        {
            public override IShape CreateShape()
            {
                return new Rectangle();
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Task 1:");
            AppConfig config = AppConfig.Instance;
            config.SetSetting("Theme", "Dark");
            config.SetSetting("Language", "English");

            Console.WriteLine(config.GetSetting("Theme"));
            Console.WriteLine(config.GetSetting("Language"));

            Console.WriteLine("\nTask 2:");
            ShapeFactory factory;

            factory = new CircleFactory();
            factory.CreateShape().Draw();

            factory = new RectangleFactory();
            factory.CreateShape().Draw();
        }
    }
}
