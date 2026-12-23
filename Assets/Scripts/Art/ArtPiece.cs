using UnityEngine;

// Lugar da decoracao no cenario. A arte de dentro muda conforme o tema
public class ArtPiece : MonoBehaviour
{
    public GameObject currentArt;

    public void ChangePiece(GameObject piece)
    {
        if (currentArt != null)
            Destroy(currentArt);

        currentArt = Instantiate(piece, transform);
        currentArt.transform.localPosition = Vector3.zero;
    }
}
