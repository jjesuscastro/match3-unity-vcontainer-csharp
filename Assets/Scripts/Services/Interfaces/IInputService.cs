using System;
using UnityEngine;

namespace Services.Interfaces {
    public interface IInputService {
        event Action<Vector2Int, Vector2Int> OnSwapRequested;
        event Action<Vector2Int> OnSwitchRequested;
    }
}