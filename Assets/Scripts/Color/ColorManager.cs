using System.Collections.Generic;
using UnityEngine;

// Sorteia as cores do cenario cada vez que o level e criado
public class ColorManager : MonoBehaviour
{
    public static ColorManager Instance;

    public List<ColorSetup> colorSetups;

    private void Awake()
    {
        // Singleton: garante que so existe um ColorManager
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    // Para cada material, sorteia uma cor da lista dele
    public void ChangeColors()
    {
        foreach (var setup in colorSetups)
        {
            Color color = setup.colors[Random.Range(0, setup.colors.Count)];

            // Neste projeto (URP) a cor do material se chama _BaseColor
            setup.material.SetColor("_BaseColor", color);
        }
    }
}

// Um material e as cores que podem ser sorteadas para ele
[System.Serializable]
public class ColorSetup
{
    public Material material;
    public List<Color> colors;
}
