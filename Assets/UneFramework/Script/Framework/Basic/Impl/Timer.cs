using System;
using System.Collections;
using UnityEngine;

public class Timer : MonoBehaviour,ITimer
{
    private float delay;
    private float interval;
    private bool isLooping;
    private Action callback;
    private Coroutine timerCoroutine;

    // 当前计时器状态
    public bool IsRunning { get; private set; }
    public bool IsPaused { get; private set; }

    /// <summary>
    /// 创建并启动计时器
    /// </summary>
    /// <param name="mono">MonoBehaviour实例</param>
    /// <param name="delay">延迟时间(秒)</param>
    /// <param name="callback">回调方法</param>
    /// <param name="interval">循环间隔(秒，0表示单次执行)</param>
    /// <returns>Timer实例</returns>
    public static Timer Start(MonoBehaviour mono, float delay, Action callback, float interval = 0f)
    {
        Timer timer = mono.gameObject.AddComponent<Timer>();
        timer.Initialize(delay, callback, interval);
        timer.StartTimer();
        return timer;
    }

    private void Initialize(float delay, Action callback, float interval)
    {
        this.delay = delay;
        this.callback = callback;
        this.interval = interval;
        this.isLooping = interval > 0;
    }

    private void StartTimer()
    {
        if (timerCoroutine != null)
            StopCoroutine(timerCoroutine);

        timerCoroutine = StartCoroutine(TimerRoutine());
        IsRunning = true;
        IsPaused = false;
    }

    private IEnumerator TimerRoutine()
    {
        // 初始延迟
        yield return new WaitForSeconds(delay);

        do
        {
            // 执行回调
            callback?.Invoke();

            if (isLooping)
            {
                // 等待间隔时间
                yield return new WaitForSeconds(interval);
            }
        } while (isLooping && IsRunning);

        // 单次执行完成后自动销毁
        if (!isLooping)
        {
            Destroy(this);
        }
    }

    /// <summary>
    /// 暂停计时器
    /// </summary>
    public void Pause()
    {
        if (IsRunning && !IsPaused)
        {
            StopCoroutine(timerCoroutine);
            IsPaused = true;
        }
    }

    /// <summary>
    /// 恢复计时器
    /// </summary>
    public void Resume()
    {
        if (IsRunning && IsPaused)
        {
            timerCoroutine = StartCoroutine(TimerRoutine());
            IsPaused = false;
        }
    }

    /// <summary>
    /// 停止并销毁计时器
    /// </summary>
    public void Stop()
    {
        IsRunning = false;
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
        }
        Destroy(this);
    }

    void OnDestroy()
    {
        IsRunning = false;
        callback = null;
    }
}