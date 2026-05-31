using System.Collections.Generic;
using UnityEngine;

namespace UneFramework
{
    public class TextureSequencePlayer : MonoBehaviour
    {
        [SerializeField] private MeshRenderer mRenderer;
        [SerializeField] private float mInterval = 0.1f;
        [SerializeField] private bool mLoop = true;
        [SerializeField] private List<Texture> mTextures = new List<Texture>();

        private int mCurrentIndex;
        private float mTimer;
        private bool mStopped;

        private void OnEnable()
        {
            mStopped = false;
            mTimer = 0f;
            mCurrentIndex = 0;
            if (mRenderer != null && mTextures != null && mTextures.Count > 0 && mTextures[0] != null)
                mRenderer.material.mainTexture = mTextures[0];
        }

        private void Update()
        {
            if (mStopped || mRenderer == null || mTextures == null || mTextures.Count == 0)
                return;

            mTimer += Time.deltaTime;
            if (mTimer < mInterval)
                return;

            mTimer = 0f;
            mCurrentIndex++;
            if (mCurrentIndex >= mTextures.Count)
            {
                if (mLoop)
                    mCurrentIndex = 0;
                else
                {
                    mCurrentIndex = mTextures.Count - 1;
                    mStopped = true;
                    return;
                }
            }

            var mat = mRenderer.material;
            if (mat != null && mTextures[mCurrentIndex] != null)
                mat.mainTexture = mTextures[mCurrentIndex];
        }

        public void Play()
        {
            mStopped = false;
            mTimer = 0f;
            mCurrentIndex = 0;
            if (mRenderer != null && mTextures != null && mTextures.Count > 0 && mTextures[0] != null)
                mRenderer.material.mainTexture = mTextures[0];
        }

        public void Stop()
        {
            mStopped = true;
        }
    }
}
