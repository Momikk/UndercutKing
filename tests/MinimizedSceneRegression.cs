using UndercutKing;

internal static class MinimizedSceneRegression
{
    internal static void Run()
    {
        var checks = 0;
        void Check(bool condition, string message)
        {
            checks++;
            if (!condition) throw new Exception(message);
        }

        var scene = new MinimizedScene();
        var disabled = false;
        var external = false;
        void Tick(bool iconic = false, bool visible = true, bool active = false,
            bool inWorld = true, bool zoning = false, nint renderer = 1)
        {
            var pause = MinimizedScene.ShouldPause(iconic, visible, active, inWorld, zoning);
            scene.Apply(renderer, ref disabled, pause, () => external);
        }

        Tick();
        Check(!disabled, "Visible background window must render");
        Tick(iconic: true);
        Check(disabled && scene.HasRequest, "Taskbar minimization pauses the scene");
        Tick(active: true);
        Check(!disabled && !scene.HasRequest, "Foreground restore releases the pause");
        Tick(visible: false);
        Tick(visible: false);
        Check(disabled && scene.HasRequest, "DR tray hiding pauses without WS_MINIMIZE");
        Tick();
        Check(!disabled, "Restoring without focus must resume the scene");
        Tick(visible: false);
        Tick(visible: false, zoning: true);
        Check(!disabled, "Zone loading must release the pause");
        Tick(visible: false);
        Tick(visible: false, inWorld: false);
        Check(!disabled, "Logout must release the pause");
        Tick(visible: false, active: true);
        Check(!disabled, "Foreground takes precedence during a window transition");
        disabled = true;
        Tick(visible: false);
        Tick();
        Check(disabled && !scene.HasRequest, "A pre-existing pause belongs to its original owner");
        disabled = false;
        Tick(iconic: true);
        external = true;
        Tick();
        Check(disabled && !scene.HasRequest, "An overlapping ECommons request remains active on restore");
        external = false;
        disabled = false;
        Tick(visible: false);
        Tick(renderer: 2);
        Check(disabled && !scene.HasRequest, "Do not reset a replacement renderer's state");
        disabled = false;
        Tick(visible: false);
        scene.Apply(1, ref disabled, false, () => false);
        Check(!disabled && !scene.HasRequest, "Disabling or unloading while minimized resumes rendering");
        Console.WriteLine($"PASS: {checks} minimized scene, tray restoration and render ownership scenarios");
    }
}
