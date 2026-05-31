using UnityEngine;

namespace UneFramework
{
    public class BillboardFacer : MonoBehaviour
    {
        private Transform mCamTransform;

        private void LateUpdate()
        {
            if (mCamTransform == null)
            {
                var cam = Camera.main;
                if (cam == null) return;
                mCamTransform = cam.transform;
            }

            transform.rotation = mCamTransform.rotation;
        }
    }
}
