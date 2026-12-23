// A moeda herda do item base e so muda o que acontece ao coletar
public class ItemCollectableCoin : ItemCollectableBase
{
    private void Start()
    {
        CoinsAnimatorManager.Instance.RegisterCoin(this);
    }

    protected override void OnCollect()
    {
        base.OnCollect();
        ItemManager.Instance.AddCoins();
    }
}
