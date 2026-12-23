using UnityEngine;

// A moeda herda do item base e so muda o que acontece ao coletar
public class ItemCollectableCoin : ItemCollectableBase
{
    public ParticleSystem coinParticle;

    private void Start()
    {
        CoinsAnimatorManager.Instance.RegisterCoin(this);
    }

    protected override void OnCollect()
    {
        base.OnCollect();
        ItemManager.Instance.AddCoins();

        if (coinParticle != null)
        {
            // Tira a particula de dentro da moeda, para nao sumir junto com ela
            coinParticle.transform.SetParent(null);
            coinParticle.Play();
        }
    }
}
