using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

// Faz as moedas aparecerem uma depois da outra, crescendo de 0 para 1
public class CoinsAnimatorManager : MonoBehaviour
{
    public static CoinsAnimatorManager Instance;

    public List<ItemCollectableCoin> itens;

    [Header("Animation")]
    public float scaleDuration = .3f;
    public float scaleTimeBetweenPieces = .05f;
    public Ease ease = Ease.OutBack;

    private void Awake()
    {
        // Singleton: garante que so existe um CoinsAnimatorManager
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    // Cada moeda chama esta funcao quando e criada
    public void RegisterCoin(ItemCollectableCoin coin)
    {
        if (!itens.Contains(coin))
        {
            itens.Add(coin);
            coin.transform.localScale = Vector3.zero;
        }
    }

    public void StartAnimations()
    {
        StartCoroutine(ScalePiecesByTime());
    }

    private IEnumerator ScalePiecesByTime()
    {
        Sort();

        for (int i = 0; i < itens.Count; i++)
        {
            itens[i].transform.DOScale(1, scaleDuration).SetEase(ease);
            yield return new WaitForSeconds(scaleTimeBetweenPieces);
        }
    }

    // Coloca as moedas em ordem, da mais perto para a mais longe
    private void Sort()
    {
        itens = itens.OrderBy(x => Vector3.Distance(transform.position, x.transform.position)).ToList();
    }
}
