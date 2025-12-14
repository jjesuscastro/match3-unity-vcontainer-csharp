using System;
using UnityEngine;

namespace Services.Interfaces {
    public interface IInputService {
        event Action<Vector2> OnPointerDown;
        event Action<Vector2> OnPointerUp;
    }
}