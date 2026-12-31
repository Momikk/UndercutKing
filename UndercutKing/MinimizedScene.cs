namespace UndercutKing;

// The renderer identity is only used for comparison. Each update obtains a
// fresh instance from the SDK before reading or changing the scene flag.
internal sealed class MinimizedScene
{
    private nint owner;
    public bool HasRequest => owner != 0;

    public static bool ShouldPause(bool minimized, bool visible, bool foreground, bool inWorld, bool transitioning)
        => inWorld && !transitioning && !foreground && (minimized || !visible);

    public void Apply(nint renderer, ref bool disabled, bool pause, Func<bool> otherRequests)
    {
        if (renderer == 0) return;
        if (owner != renderer) owner = 0;
        if (pause)
        {
            if (disabled) return;
            disabled = true;
            owner = renderer;
        }
        else if (owner != 0)
        {
            // AutoRetainer and other ECommons clients can request a pause while
            // we are minimized. In that case their manager handles the resume.
            if (disabled && !otherRequests()) disabled = false;
            owner = 0;
        }
    }
}
