using UnityEngine;
using TMPro;
using Valve.VR.InteractionSystem;

public class PauseAnimation : MonoBehaviour
{
    public Animator targetAnimator;
    public TMP_Text statusText;

    public void ToggleAnimation()
    {
        if (targetAnimator == null) { 
            Debug.LogWarning("targetAnimator == null"); 
            
            return; 
        }

        bool isPaused = Mathf.Approximately(targetAnimator.speed, 0f);
        targetAnimator.speed = isPaused ? 1f : 0f;

        if (statusText != null)
        {
            statusText.text = isPaused
                ? "Нажмите для паузы анимации"
                : "Нажмите для воспроизведения анимации";
        }

        Debug.Log(isPaused ? "Анимация запущена" : "Анимация поставлена на паузу");
    }
}
