using System;
using System.Collections;
using UnityEngine;

public class UneTimer : MonoBehaviour,IUneTimer
{
    private float delay;
    private float interval;
    private bool isLooping;
    private Action callback;
    private Coroutine UneTimerCoroutine;

    // ��ǰ��ʱ��״̬
    public bool IsRunning { get; private set; }
    public bool IsPaused { get; private set; }

    /// <summary>
    /// ������������ʱ��
    /// </summary>
    /// <param name="mono">MonoBehaviourʵ��</param>
    /// <param name="delay">�ӳ�ʱ��(��)</param>
    /// <param name="callback">�ص�����</param>
    /// <param name="interval">ѭ�����(�룬0��ʾ����ִ��)</param>
    /// <returns>UneTimerʵ��</returns>
    public static UneTimer Start(MonoBehaviour mono, float delay, Action callback, float interval = 0f)
    {
        UneTimer UneTimer = mono.gameObject.AddComponent<UneTimer>();
        UneTimer.Initialize(delay, callback, interval);
        UneTimer.StartUneTimer();
        return UneTimer;
    }

    private void Initialize(float delay, Action callback, float interval)
    {
        this.delay = delay;
        this.callback = callback;
        this.interval = interval;
        this.isLooping = interval > 0;
    }

    private void StartUneTimer()
    {
        if (UneTimerCoroutine != null)
            StopCoroutine(UneTimerCoroutine);

        UneTimerCoroutine = StartCoroutine(UneTimerRoutine());
        IsRunning = true;
        IsPaused = false;
    }

    private IEnumerator UneTimerRoutine()
    {
        // ��ʼ�ӳ�
        yield return new WaitForSeconds(delay);

        do
        {
            // ִ�лص�
            callback?.Invoke();

            if (isLooping)
            {
                // �ȴ����ʱ��
                yield return new WaitForSeconds(interval);
            }
        } while (isLooping && IsRunning);

        // ����ִ����ɺ��Զ�����
        if (!isLooping)
        {
            Destroy(this);
        }
    }

    /// <summary>
    /// ��ͣ��ʱ��
    /// </summary>
    public void Pause()
    {
        if (IsRunning && !IsPaused)
        {
            StopCoroutine(UneTimerCoroutine);
            IsPaused = true;
        }
    }

    /// <summary>
    /// �ָ���ʱ��
    /// </summary>
    public void Resume()
    {
        if (IsRunning && IsPaused)
        {
            UneTimerCoroutine = StartCoroutine(UneTimerRoutine());
            IsPaused = false;
        }
    }

    /// <summary>
    /// ֹͣ�����ټ�ʱ��
    /// </summary>
    public void Stop()
    {
        IsRunning = false;
        if (UneTimerCoroutine != null)
        {
            StopCoroutine(UneTimerCoroutine);
        }
        Destroy(this);
    }

    void OnDestroy()
    {
        IsRunning = false;
        callback = null;
    }
}