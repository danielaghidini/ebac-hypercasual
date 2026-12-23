using System.Collections.Generic;
using UnityEngine;

// Central das animacoes: os outros scripts so pedem qual animacao tocar
public class AnimatorManager : MonoBehaviour
{
    public enum AnimationType
    {
        IDLE,
        RUN,
        DEAD
    }

    public Animator animator;
    public List<AnimatorSetup> animatorSetups;

    // Procura a animacao na lista e dispara o trigger dela no Animator
    public void Play(AnimationType type, float currentSpeedFactor = 1f)
    {
        foreach (var animation in animatorSetups)
        {
            if (animation.type == type)
            {
                animator.SetTrigger(animation.trigger);
                animator.speed = animation.speed * currentSpeedFactor;
                break;
            }
        }
    }

    // Muda so a velocidade da animacao que ja esta tocando
    public void ChangeSpeed(float speedFactor)
    {
        animator.speed = speedFactor;
    }
}

// Liga cada tipo de animacao ao nome do trigger e a velocidade dela
[System.Serializable]
public class AnimatorSetup
{
    public AnimatorManager.AnimationType type;
    public string trigger;
    public float speed = 1f;
}
