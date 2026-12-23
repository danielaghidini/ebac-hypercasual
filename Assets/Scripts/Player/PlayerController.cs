using TMPro;
using UnityEngine;

// Faz o personagem correr para frente e controla o inicio e o fim do jogo
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    [Header("Lerp")]
    public Transform target;
    public float lerpSpeed = 5f;

    public float speed = 8f;

    [Header("Tags")]
    public string tagToCheckEnemy = "Enemy";
    public string tagToCheckEndLine = "EndLine";

    public GameObject endScreen;

    [Header("Power Ups")]
    public TextMeshPro uiTextPowerUp;
    public bool invencible = false;

    private bool _canRun;
    private Vector3 _pos;
    private float _currentSpeed;
    private Vector3 _startPosition;

    private void Awake()
    {
        // Singleton: garante que so existe um PlayerController
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        _startPosition = transform.position;
        ResetSpeed();
        SetPowerUpText("");
    }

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
        transform.Translate(transform.forward * _currentSpeed * Time.deltaTime);
    }

    // Bateu em um obstaculo
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag(tagToCheckEnemy))
        {
            // Invencivel nao perde
            if (!invencible) EndGame();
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

    #region POWER UPS
    // Mostra em cima do personagem o nome do power up ativo
    public void SetPowerUpText(string s)
    {
        uiTextPowerUp.text = s;
    }

    public void PowerUpSpeedUp(float f)
    {
        _currentSpeed = f;
    }

    public void ResetSpeed()
    {
        _currentSpeed = speed;
    }

    public void SetInvencible(bool b)
    {
        invencible = b;
    }

    public void ChangeHeight(float amount)
    {
        Vector3 p = transform.position;
        p.y = _startPosition.y + amount;
        transform.position = p;
    }

    public void ResetHeight()
    {
        Vector3 p = transform.position;
        p.y = _startPosition.y;
        transform.position = p;
    }
    #endregion
}
