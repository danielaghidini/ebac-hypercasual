using UnityEngine;

// Base de todos os power ups. Herda do item coletavel, igual a moeda
public class PowerUpBase : ItemCollectableBase
{
    [Header("Power Up")]
    public float duration = 2f;

    protected override void OnCollect()
    {
        base.OnCollect();
        PlayerController.Instance.Bounce();
        StartPowerUp();
    }

    // Comeca o efeito e agenda o fim dele
    protected virtual void StartPowerUp()
    {
        Invoke(nameof(EndPowerUp), duration);
    }

    protected virtual void EndPowerUp()
    {
    }
}
