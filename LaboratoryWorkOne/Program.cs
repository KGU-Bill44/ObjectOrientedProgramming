using LaboratoryWorkOne;
using LaboratoryWorkOne.MathFigure;

List<Shape> figures = new List<Shape>(100);
Random random = new Random();

for (int i = 0; i < 100; i++)
{
    figures.Add(ShapeUtil.CreateRandomFigureBtType(random.Next(0, 3)));
}

foreach (var shape in figures)
{
    Console.WriteLine($"Фигура {shape.GetName()} имеет площадь равную {shape.Square():F2} и периметр равный {shape.Perimeter():F2}");
}