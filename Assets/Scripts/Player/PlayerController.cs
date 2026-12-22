using UnityEngine;

// Faz o personagem correr para frente e controla o inicio e o fim do jogo
public class PlayerController : MonoBehaviour
{
    [Header("Lerp")]
    public Transform target;
    public float lerpSpeed = 5f;

    public float speed = 8f;

    [Header("Tags")]
    public string tagToCheckEnemy = "Enemy";
    public string tagToCheckEndLine = "EndLine";

    public GameObject endScreen;

    private bool _canRun;
    private Vector3 _pos;

    private void Update()
    {
        if (!_canRun) return;

        // Copia so o X do target. Y e Z continuam sendo os do personagem
        _pos = target.position;
        _pos.y = transform.position.y;
        _pos.z = transform.position.z;

        // Vai para o lado com um pequeno atraso, para ficar suave
        transform.position = Vector3.Lerp(transform.position, _pos, lerpSpeed * Time.deltaTime);

        // Anda para frente
        transform.Translate(transform.forward * speed * Time.deltaTime);
    }

    // Bateu em um obstaculo
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag(tagToCheckEnemy))
        {
            EndGame();
        }
    }

    // Passou pela linha de chegada
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag(tagToCheckEndLine))
        {
            EndGame();
        }
    }

    private void EndGame()
    {
        _canRun = false;
        endScreen.SetActive(true);
    }

    // Chamado pelo botao Jogar
    public void StartToRun()
    {
        _canRun = true;
    }
}
