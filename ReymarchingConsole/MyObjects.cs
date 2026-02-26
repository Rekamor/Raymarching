using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace RaymarchingConsole;

public static class Funcs
{
    public static double Clamp(double value, double min, double max)
    {
        return Math.Min(Math.Max(value, min), max);
    }
    
    public static double Clamp(double value, double max)
    {
        return Math.Min(Math.Max(value, 0), max);
    }

    public static double Mod(double value, double max)
    {
        if (value > 0){ return value % max; }
        else { return value % max + max; }
    }
    public static Vector3D Mod(Vector3D vec, Vector3D maxVec)
    {
        return new Vector3D(Mod(vec.X, maxVec.X), Mod(vec.Y, maxVec.Y), Mod(vec.Z, maxVec.Z));
    }
    public static Vector3D Abs(Vector3D vec)
    {
        return new Vector3D(Math.Abs(vec.X), Math.Abs(vec.Y), Math.Abs(vec.Z));
    }

    public static Vector3D Max(Vector3D vec1, Vector3D vec2)
    {
        return new Vector3D(Math.Max(vec1.X, vec2.X), Math.Max(vec1.Y, vec2.Y), Math.Max(vec1.Z, vec2.Z));
    }

    public static Vector3D Gradient(Vector3D col1, Vector3D col2, double percent)
    {
        return col1 * (1 - percent) + col2 * percent;
    }

    public static Color ToColor(Vector3D color)
    {
        if (color.X >= 0 && color.Y >= 0 && color.Z >= 0 && color.X <= 255 && color.Y <= 255 && color.Z <= 255)
        {
            return Color.FromRgb((byte)Math.Round(color.X), (byte)Math.Round(color.Y), (byte)Math.Round(color.Z));
        }
        else
        {
            throw new Exception("Invalid сolor");
        }
    }

    public static double SoftMin(double a, double b, double k)
    {
        if(k == 0) return Math.Min(a, b);
        k *= 4.0;
        double x = (b-a)/k;
        double g = (x> 1.0) ? x :
            (x<-1.0) ? 0.0 :
            (x*(2.0+x)+1.0)/4.0;
        return b - k * g;
    }
    
    public static double Circle(double radius, Vector2D pos, Vector2D camPos)
    {
        return (pos - camPos).Length() - radius;
    }

    public static int Cell(Vector3D pos)
    {
        return (Mod(pos.X, 2) - 1) * (Mod(pos.Y, 2) - 1) * (Mod(pos.Z, 2) - 1) > 0 ? 1 : 0;
    }
}

public static class Extensions
{
    public static Vector3D ToNormVector3D(this Color color)
    {
        var pixel = color.ToPixel<Rgb24>();
        byte max = Math.Max(Math.Max(pixel.R, pixel.G), pixel.B);
        if (max == 0) return new Vector3D(0);
        return new Vector3D(pixel.R, pixel.G, pixel.B) / max;
    }
    public static Vector3D ToVector3D(this Color color)
    {
        var pixel = color.ToPixel<Rgb24>();
        return new Vector3D(pixel.R, pixel.G, pixel.B);
    }
}

public class Ball : RaymarchingObj
{
    public Ball(double radius, Vector3D pos, Vector3D color)
    {
        Radius = radius;
        Position = pos;
        SetColor(color);
    }
    public Ball(double radius, Vector3D pos, Color color)
    {
        Radius = radius;
        Position = pos;
        SetColor(color);
    }

    public override double GetDistance(Vector3D point)
    {
        return (Position - point).Length() - Radius;
    }
    public override Vector3D GetColor(Vector3D point)
    {
        return ObjColor;
    }
    public double Radius { get; set; }
    public Vector3D Position { get; set; }
}

public class Cube : RaymarchingObj
{
    public Cube(double size, Vector3D pos, Vector3D color)
    {
        Size = size;
        Position = pos;
        SetColor(color);
    }

    public Cube(double size, Vector3D pos, Color color)
    {
        Size = size;
        Position = pos;
        SetColor(color);
    }

    public override double GetDistance(Vector3D point)
    {
        Vector3D q = Funcs.Abs(point - Position) - new Vector3D(Size);
        return Funcs.Max(q, new Vector3D(0)).Length() + Math.Min(Math.Max(q.X, Math.Max(q.Y, q.Z)), 0);
    }
    
    public override Vector3D GetColor(Vector3D point)
    {
        return ObjColor;
    }

    public double Size { get; set; }
    public Vector3D Position { get; set; }
}

public class Torus : RaymarchingObj
{
    public Torus(double radius, double size, Vector3D pos, Vector3D color)
    {
        Radius = radius;
        Position = pos;
        Size = size;
        SetColor(color);
    }
    public Torus(double radius, double size, Vector3D pos, Color color)
    {
        Radius = radius;
        Position = pos;
        Size = size;
        SetColor(color);
    }

    public override double GetDistance(Vector3D point)
    { 
        Vector2D q = new Vector2D(Funcs.Circle(Radius, Position.XZ(), point.XZ()), point.Y - Position.Y);
        return q.Length() - Size;
    }

    public override Vector3D GetColor(Vector3D point)
    {
        return ObjColor;
    }
    public double Radius { get; set; }
    public double Size { get; set; }
    public Vector3D Position { get; set; }
}

public class Plane : RaymarchingObj
{
    public Plane(double y, Vector3D color)
    {
        SetColor(color);
        Y = y;
    }
    public Plane(double y, Color color)
    {
        SetColor(color);
        Y = y;
    }
    public double Y { get; set; }
    public override double GetDistance(Vector3D point)
    {
        return point.Y - Y;
    }
    public override Vector3D GetColor(Vector3D point)
    {
        return ObjColor;
    }
}