using FishNet.Connection;
using FishNet.Object;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    public class CameraController : NetworkBehaviour
    {
        [SerializeField] private GameObject _camera;

        private ViewAngles _viewAngles;
        
        public void Construct(ViewAngles viewAngles)
        {
            _viewAngles = viewAngles;
        }

        public override void OnOwnershipClient(NetworkConnection prevOwner)
        {
            if (IsOwner)
            {
                _camera.SetActive(true);
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            else
            {
                _camera.SetActive(false);
            }
        }

        private void LateUpdate()
        {
            if (!IsOwner) return;
            
            _camera.transform.rotation = Quaternion.Euler(_viewAngles.Pitch, _viewAngles.Yaw, 0f);
        }
    }
}
