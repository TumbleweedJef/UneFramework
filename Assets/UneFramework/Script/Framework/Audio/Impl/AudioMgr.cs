using UnityEngine;

namespace UneFramework
{
    public class AudioMgr : IAudioMgr
    {
        // 背景音乐和音效的 AudioSource
        private AudioSource _backgroundMusicSource;
        private float _backgroundMusicVolume = 1f; // 背景音乐音量
        private float _soundEffectVolume = 1f; // 音效音量

        // 存储音效管理
        private AudioSource _currentSoundEffectSource;

        // 新增对话管理
        private AudioSource _dialogueSource;
        private float _dialogueVolume = 1f; // 对话音量

        public void Initialize()
        {
            if (_backgroundMusicSource == null)
            {
                GameObject musicObject = new GameObject("BackgroundSource");
                _backgroundMusicSource = musicObject.AddComponent<AudioSource>();
                _backgroundMusicSource.loop = true;
            }

            // 初始化对话 AudioSource
            if (_dialogueSource == null)
            {
                GameObject dialogueObject = new GameObject("DialogueSource");
                _dialogueSource = dialogueObject.AddComponent<AudioSource>();
                _dialogueSource.loop = false; // 对话不循环
                _dialogueSource.volume = _dialogueVolume;
            }
        }

        public void Deserialize()
        {
            //TODO
        }

        // 播放背景音乐
        public void PlayBackgroundMusic(AudioClip clip)
        {
            if (clip == null)
            {
                _backgroundMusicSource.Stop();
                _backgroundMusicSource.clip = null;
            }

            if (_backgroundMusicSource.clip != clip)
            {
                _backgroundMusicSource.clip = clip;
                _backgroundMusicSource.Play();
            }
        }

        // 停止播放背景音乐
        public void StopBackgroundMusic()
        {
            _backgroundMusicSource.Stop();
        }

        // 暂停背景音乐
        public void PauseBackgroundMusic()
        {
            _backgroundMusicSource.Pause();
        }

        // 设置背景音乐音量
        public void SetBackgroundMusicVolume(float volume)
        {
            _backgroundMusicVolume = Mathf.Clamp(volume, 0f, 1f);
            _backgroundMusicSource.volume = _backgroundMusicVolume;
        }

        // 获取当前背景音乐音量
        public float GetBackgroundMusicVolume()
        {
            return _backgroundMusicVolume;
        }

        // 播放音效
        public void PlaySoundEffect(AudioClip clip)
        {
            if (_currentSoundEffectSource != null && _currentSoundEffectSource.isPlaying)
            {
                // 防止音效播放时重叠
                _currentSoundEffectSource.Stop();
            }

            GameObject soundObject = new GameObject("SoundEffect");
            _currentSoundEffectSource = soundObject.AddComponent<AudioSource>();
            _currentSoundEffectSource.clip = clip;
            _currentSoundEffectSource.volume = _soundEffectVolume;
            _currentSoundEffectSource.Play();
            GameObject.Destroy(soundObject, clip.length);
        }

        // 在指定位置播放音效
        public void PlaySoundAtLocation(AudioClip clip, Vector3 location)
        {
            GameObject soundObject = new GameObject("SoundEffect");
            soundObject.transform.position = location;
            AudioSource audioSource = soundObject.AddComponent<AudioSource>();
            audioSource.clip = clip;
            audioSource.volume = _soundEffectVolume;
            audioSource.Play();
            GameObject.Destroy(soundObject, clip.length);
        }

        // 设置音效音量
        public void SetSoundEffectVolume(float volume)
        {
            _soundEffectVolume = Mathf.Clamp(volume, 0f, 1f);
        }

        // 获取当前音效音量
        public float GetSoundEffectVolume()
        {
            return _soundEffectVolume;
        }

        // ================= 新增对话功能 =================
        // 播放对话（覆盖当前正在播放的对话）
        public void PlayDialogue(AudioClip clip)
        {
            if (_dialogueSource.isPlaying)
            {
                _dialogueSource.Stop();
            }
            _dialogueSource.clip = clip;
            _dialogueSource.Play();
        }

        // 暂停对话
        public void PauseDialogue()
        {
            if (_dialogueSource.isPlaying)
            {
                _dialogueSource.Pause();
            }
        }

        // 停止对话
        public void StopDialogue()
        {
            _dialogueSource.Stop();
        }

        // 设置对话音量
        public void SetDialogueVolume(float volume)
        {
            _dialogueVolume = Mathf.Clamp(volume, 0f, 1f);
            _dialogueSource.volume = _dialogueVolume;
        }

        // 获取对话音量
        public float GetDialogueVolume()
        {
            return _dialogueVolume;
        }

        public void CleanUp()
        {
            if (_backgroundMusicSource != null)
            {
                GameObject.Destroy(_backgroundMusicSource.gameObject);
            }
            if (_dialogueSource != null)
            {
                GameObject.Destroy(_dialogueSource.gameObject);
            }
        }


    }
}
