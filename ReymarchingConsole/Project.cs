using SixLabors.ImageSharp;
using System.Runtime.CompilerServices;

namespace RaymarchingConsole;

public class Project
{
    static void Main()
    {
        int screenWidth = 250;
        int screenHeight = 200;
        double fov = 1.5;
        
        Raymarching raym = new Raymarching(screenWidth, screenHeight, (double)screenWidth / screenHeight * fov, fov);
        
        raym.MaxIterations = 250;
        raym.MinDistance = 0.001;
        raym.CameraPosition = new Vector3D(-5, 1.5, -1);

        raym.CameraDirection = (raym.CameraPosition * -1).Normalized();
        
        raym.LightPosition= new Vector3D(-40, 100, 20);

        raym.BackgroundColor = Color.DarkGray;
        
        raym.Objects.Add(new Ball(1, new Vector3D(0,0,-1.2), new Vector3D(5, 1, 1)));
        raym.Objects.Add(new Cube(1, new Vector3D(0,0,1.2), new Vector3D(5, 1, 1)));
        raym.Objects.Add(new Plane(-1.2, new Vector3D(5, 1, 1)));
        
        
        string? projectDir = Path.GetDirectoryName(GetSourceFilePath()); 
        string fullPath = Path.Combine(projectDir ?? string.Empty, "picture.png");
        
        
        var picture = raym.Render();
        picture.SaveAsPng(fullPath);
        
    }

    static string GetSourceFilePath([CallerFilePath] string? path = null) => path ?? string.Empty;
}