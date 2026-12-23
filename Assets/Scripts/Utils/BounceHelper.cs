using DG.Tweening;
using UnityEngine;

// Faz o objeto crescer um pouco e voltar ao tamanho normal
public class BounceHelper : MonoBehaviour
{
    [Header("Animation")]
    public float scaleDuration = .2f;
    public float scaleBounce = 1.2f;
    public Ease ease = Ease.Linear;

    public void Bounce()
    {
        // Para a escala anterior, se ainda estiver acontecendo, e volta para 1
        transform.DOKill();
        transform.localScale = Vector3.one;

        // 2 loops com Yoyo: vai ate 1.2 e volta para 1
        transform.DOScale(scaleBounce, scaleDuration).SetEase(ease).SetLoops(2, LoopType.Yoyo);
    }
}
