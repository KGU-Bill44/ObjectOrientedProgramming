namespace LaboratoryWorkTwo.DrawObject;

public interface IDrawable
{
    public void OnDraw(Graphics graphics, Rectangle clipRectangle);
    public bool Includes(Point point);
}