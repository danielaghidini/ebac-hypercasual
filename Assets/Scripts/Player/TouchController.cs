using UnityEngine;

// Move este objeto para os lados quando o jogador clica (ou toca) e arrasta
public class TouchController : MonoBehaviour
{
    public Vector2 pastPosition;
    public float velocity = 0.01f;

    [Header("Limite da pista")]
    public float limitX = 2.5f;

    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            // Posicao do dedo agora menos a posicao no frame passado
            Move(Input.mousePosition.x - pastPosition.x);
        }

        pastPosition = Input.mousePosition;
    }

    public void Move(float speed)
    {
        transform.position += Vector3.right * speed * velocity;

        // Nao deixa sair da pista
        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x, -limitX, limitX);
        transform.position = position;
    }
}
