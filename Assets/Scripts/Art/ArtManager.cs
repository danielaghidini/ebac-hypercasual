using System.Collections.Generic;
using UnityEngine;

// Guarda qual decoracao pertence a cada tema
public class ArtManager : MonoBehaviour
{
    public enum ArtType
    {
        TYPE_01,
        TYPE_02,
        TYPE_03
    }

    public static ArtManager Instance;

    public List<ArtSetup> artSetups;

    private void Awake()
    {
        // Singleton: garante que so existe um ArtManager
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    // Procura na lista a configuracao do tema pedido
    public ArtSetup GetSetupByType(ArtType artType)
    {
        foreach (var setup in artSetups)
        {
            if (setup.artType == artType)
                return setup;
        }

        return null;
    }
}

[System.Serializable]
public class ArtSetup
{
    public ArtManager.ArtType artType;
    public GameObject gameObject;
}
