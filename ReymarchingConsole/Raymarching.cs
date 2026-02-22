using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace RaymarchingConsole;

public class Raymarching
{
    public Raymarching(int screenWidth, int screenHeight, double cameraWidth = 16.0/9, double cameraHeight = 1,
        params List<RaymarchingObj> objects)
    {
        MaxIterations = 100;
        MinDistance = 0.01;
        LightPosition = new Vector3D(0, 1, 1);
        BackgroundColor = Color.Black;
        MinBrightness = 64;
        FogDistance = 50;
        CameraWidth = cameraWidth;
        CameraHeight = cameraHeight;
        ScreenWidth = screenWidth;
        ScreenHeight = screenHeight;
        Objects = objects;
    }
    
    public Raymarching(int screenWidth, int screenHeight, double cameraWidth = 16.0/9, double cameraHeight = 1)
    {
        MaxIterations = 100;
        MinDistance = 0.001;
        LightPosition = new Vector3D(0, 1, 1);
        BackgroundColor = Color.Black;
        MinBrightness = 64;
        FogDistance = 50;
        CameraWidth = cameraWidth;
        CameraHeight = cameraHeight;
        ScreenWidth = screenWidth;
        ScreenHeight = screenHeight;
        Objects = new List<RaymarchingObj>();
    }
    
    public List<RaymarchingObj> Objects { get; }
    
    public Vector3D CameraPosition { get; set; }
    public Vector3D CameraDirection { get; set; }
    
    public Vector3D LightPosition { get; set; }
    public int MaxIterations {get; set;}
    public double MinDistance {get; set;}

    public double CameraWidth {get; set;}
    public double CameraHeight {get; set;}
    
    public int ScreenWidth { get; }
    public int ScreenHeight { get; }
    
    public Color BackgroundColor { get; set; }
    
    public byte MinBrightness { get; set; }
    
    public double FogDistance { get; set; }

    public Image<Rgb24> Render()
    {
        Image<Rgb24> result = new Image<Rgb24>(ScreenWidth, ScreenHeight);
        Vector3D xMovement = new Vector3D(-CameraDirection.Z, 0, CameraDirection.X).Normalized();
        Vector3D yMovement = CameraDirection.PerpY();
        for (int i = 0; i < ScreenWidth; i++)
        { 
            for (int j = 0; j < ScreenHeight; j++)
            {
                Vector3D direction = CameraDirection + xMovement * ((double)i / ScreenWidth - 0.5) * CameraWidth +
                                     yMovement * ((double)j / ScreenHeight - 0.5) * CameraHeight;
                Vector3D? point = Raymarch(CameraPosition, direction.Normalized());
                if (point.HasValue)
                {
                    
                    double brightness = Math.Max(Vector3D.Dot(GetNormal(point.Value), (LightPosition - point.Value).Normalized()), 0)
                        * (255 - MinBrightness) + MinBrightness;
                    Vector3D pixel = new Vector3D(brightness) * CalcColor(point.Value);
                    pixel = Funcs.Gradient(pixel, BackgroundColor.ToVector3D(), Funcs.Range((point.Value - CameraPosition).Length() / FogDistance, 1));
                    result[i, ScreenHeight - j - 1] =  Funcs.ToColor(pixel);
                }
                else result[i, ScreenHeight - j - 1] = BackgroundColor;
            }
        }
        return result;
    }
    
    public Vector3D? Raymarch(Vector3D point, Vector3D direction)
    {
        double distance;
        for (int i = 0; i < MaxIterations; i++)
        {
            distance = CalcDist(point);
            if (distance < MinDistance)  return point;
            point += direction * distance;
        }
        return null;
    }

    public double CalcDist(Vector3D point)
    {
        double distance = Objects[0].GetDistance(point);
        foreach (var obj in Objects)
        {
            distance = Funcs.SmoothMin(distance, obj.GetDistance(point), 0.15);
        }
        return distance;
    }
    
    public Vector3D CalcColor(Vector3D point)
    {
        double distance = Objects[0].GetDistance(point);
        Vector3D color = Objects[0].ObjColor;
        foreach (var obj in Objects)
        {
            if (distance > obj.GetDistance(point))
            {
                distance = obj.GetDistance(point);
                color = obj.ObjColor;
            }
        }
        
        return color;
    }

    public Vector3D GetNormal(Vector3D point)
    {
        double distance = CalcDist(point);
        double e = 0.001;
        Vector3D normal = new Vector3D(distance) - new Vector3D(CalcDist(point - new Vector3D(e,0,0)),
            CalcDist(point - new Vector3D(0,e,0)), CalcDist(point - new Vector3D(0,0,e)));
        return normal.Normalized();
    }
}

public abstract class RaymarchingObj
{
    public Vector3D ObjColor { get; private set; }

    public abstract double GetDistance(Vector3D point);

    public void SetColor(Vector3D color)
    {
        if (color.X >= 0 && color.Y >= 0 && color.Z >= 0)
        {
            ObjColor = color / Math.Max(Math.Max(color.X, color.Y), color.Z);
        }
        else
        {
            throw new Exception("Invalid сolor");
        }
    }

    public void SetColor(Color color)
    {
        ObjColor = color.ToNormVector3D();
    }
}