using System;
using Cinemachine;
using UnityEngine;

namespace UneFramework
{
    public class CameraMgr : MonoBehaviour, ICameraMgr
    {
        [SerializeField] private GameObject virtualCameraPrefab;
        [SerializeField] private CinemachineVirtualCamera activeCamera;
        [SerializeField] private Transform defFollowPoint;
        public void BindingPlayer(GameObject playerFollowPoint, PlayerCameraType playerCameraType)
        {
            switch (playerCameraType)
            {
                case PlayerCameraType.FirstPerson:
                    break;
                case PlayerCameraType.ThirdPerson:
                    GameObject cameraGo = GameObject.Instantiate(virtualCameraPrefab.gameObject);
                    defFollowPoint=playerFollowPoint.transform;
                    activeCamera = cameraGo.GetComponent<CinemachineVirtualCamera>();
                    activeCamera.Follow = playerFollowPoint.transform;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(playerCameraType), playerCameraType, null);
            }
        }

        /// <summary>
        /// 切换当前激活的相机的跟随目标
        /// </summary>
        /// <param name="playerFollowPoint">玩家角色的跟随点</param>
        public void SwitchCamera(GameObject playerFollowPoint)
        {
            if (activeCamera != null)
            {
                activeCamera.Follow=playerFollowPoint.transform;
            }
        }
        
        /// <summary>
        /// 还原相机跟随位置
        /// </summary>
        public void RestoreCamera()
        {
            if (activeCamera != null)
            {
                activeCamera.Follow=defFollowPoint;
            }
        }
    }
}