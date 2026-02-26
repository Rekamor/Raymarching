using SixLabors.ImageSharp;
using System.Runtime.CompilerServices;

namespace RaymarchingConsole;

public class Project
{
    static void Main()
    {
        int screenWidth = 1000;
        int screenHeight = 1000;
        double fov = 0.9;
        
        Raymarching raym = new Raymarching(screenWidth, screenHeight, (double)screenWidth / screenHeight * fov, fov);
        
        raym.MaxIterations = 500;
        raym.MinDistance = 0.001;
        raym.CameraPosition = new Vector3D(4);
        raym.CameraDirection = (new Vector3D(0,-0.5,0) - raym.CameraPosition).Normalized();
        
        raym.LightPosition = new Vector3D(300, 1000, 200);
        raym.FogDistance = 50;
        raym.BackgroundColor = Color.DarkGray;
        
        Plane plane = new Plane(0, new Vector3D(1, 2, 5));
        Ball ball = new Ball(2.7, new Vector3D(0), new Vector3D(1, 3, 1));
        Cube cube = new Cube(2, new Vector3D(0), new Vector3D(2, 1, 2));
        Torus torus = new Torus(1, 0.3, new Vector3D(0,1,0), new Vector3D(4, 1, 1));

        raym.Objects.Add(new SoftOnion(new Intersection(new SoftOnion(ball, cube), plane), torus, 0.4));
        
        string? projectDir = Path.GetDirectoryName(GetSourceFilePath()); 
        string fullPath = Path.Combine(projectDir ?? string.Empty, "picture.png");
        
        
        var picture = raym.Render();
        picture.SaveAsPng(fullPath);
        
    }

    static string GetSourceFilePath([CallerFilePath] string? path = null) => path ?? string.Empty;
}