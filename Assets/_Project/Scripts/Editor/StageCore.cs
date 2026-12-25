using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace HacHo.Editor
{
    /// <summary>What every stage scene starts from; the stage builders fill in the rest.</summary>
    internal struct StageCore
    {
        public Scene scene;
        public Sprite sprite;
        public MovementConfig moveConfig;
        public GrappleConfig grapple;
        public InputActionAsset actions;
        public M2DataBuilder.Content m2;
        public GameObject truong;
        public PlayerController player;
        public StageCameraController cam;
    }
}
