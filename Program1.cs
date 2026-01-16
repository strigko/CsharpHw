using CSLesson2;

namespace CSLesson2
{
        interface IShape
        {
            public void Draw() { }
        }
        class Circle : IShape
        {
            public void Draw()
            {
                Console.WriteLine("Drawing a circle");
            }
        }

        class Rectangle : IShape
        {
            public void Draw()
            {
                Console.WriteLine("Drawing a rectangle");
            }
        }

        abstract class ShapeFactory()
        {
            public abstract IShape CreateShape();    
        }

        class CircleFactory: ShapeFactory
        {
            public override IShape CreateShape()
            {
                return new Circle();
            }
        }

        class RectangleFactory : ShapeFactory
        {
            public override IShape CreateShape()
            {
                return new Rectangle();
            }
        }
}
    class Program
{
    static void Main()
    {
        ShapeFactory circleFactory = new CircleFactory();
        IShape circle = circleFactory.CreateShape();
        circle.Draw();

        ShapeFactory rectangleFactory = new RectangleFactory();
        IShape rectangle = rectangleFactory.CreateShape();
        rectangle.Draw();
    }
}