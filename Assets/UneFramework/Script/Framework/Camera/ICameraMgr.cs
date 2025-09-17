
using UnityEngine;

public enum PlayerCameraType
{
    FirstPerson,
    ThirdPerson
}
public interface ICameraMgr
{
    void BindingPlayer(GameObject playerFollowPoint, PlayerCameraType cameraType);
}