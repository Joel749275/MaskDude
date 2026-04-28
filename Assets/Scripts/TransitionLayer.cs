using System;
using UnityEngine;

public abstract class TransitionLayer : MonoBehaviour
{
    public bool IsDone { get; protected set; }
    public float Progress { get; protected set; }

    private Action callback;

    public abstract void Show(float time, float delay);
    public abstract void Hide(float time, float delay);
    public abstract void ShowImmediately();
    public abstract void HideImmediately();

    protected void InvokeAndClearCallback()
    {
        callback?.Invoke();
        callback = null;
    }

    public void SetCallback(Action cb) => callback = cb;
}