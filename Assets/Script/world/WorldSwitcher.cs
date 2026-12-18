using System;
using UnityEngine;

public static class WorldSwitcher
{
    public static bool IsInner = false;

    public static event Action OnWorldChange;

    public static void SetInner(bool inner)
        {
        if (IsInner == inner) return;

        IsInner = inner;
        OnWorldChange ?.Invoke();

}
}