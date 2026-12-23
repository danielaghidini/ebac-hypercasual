using System.Collections.Generic;
using UnityEngine;

// Monta o level juntando pedacos de cenario sorteados
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    // static: o numero do level nao se perde quando a cena recarrega
    private static int _index;

    public Transform container;
    public List<LevelPieceSetup> levelPieceSetups;

    private List<LevelPieceBase> _spawnedPieces = new List<LevelPieceBase>();
    private LevelPieceSetup _currentSetup;

    private void Awake()
    {
        // Singleton: garante que so existe um LevelManager
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        CreateLevel();
    }

    private void Update()
    {
        // Atalho para testar: troca de level antes de apertar Jogar
        if (Input.GetKeyDown(KeyCode.D))
        {
            NextLevel();
            CreateLevel();
        }
    }

    // Passa para o proximo level. Depois do ultimo, volta para o primeiro
    public void NextLevel()
    {
        _index++;

        if (_index >= levelPieceSetups.Count)
            _index = 0;
    }

    private void CreateLevel()
    {
        CleanSpawnedPieces();

        _currentSetup = levelPieceSetups[_index];

        for (int i = 0; i < _currentSetup.piecesStartNumber; i++)
            CreatePiece(_currentSetup.levelPiecesStart);

        for (int i = 0; i < _currentSetup.piecesNumber; i++)
            CreatePiece(_currentSetup.levelPieces);

        for (int i = 0; i < _currentSetup.piecesEndNumber; i++)
            CreatePiece(_currentSetup.levelPiecesEnd);

        ColorManager.Instance.ChangeColors();
    }

    private void CreatePiece(List<LevelPieceBase> list)
    {
        // Sorteia um pedaco da lista
        LevelPieceBase piece = list[Random.Range(0, list.Count)];
        LevelPieceBase spawnedPiece = Instantiate(piece, container);
        spawnedPiece.transform.localPosition = Vector3.zero;

        // Se ja existe um pedaco, o novo comeca onde o ultimo termina
        if (_spawnedPieces.Count > 0)
        {
            LevelPieceBase lastPiece = _spawnedPieces[_spawnedPieces.Count - 1];
            spawnedPiece.transform.position = lastPiece.endPiece.position;
        }

        // Troca a decoracao pela do tema deste level
        foreach (var p in spawnedPiece.GetComponentsInChildren<ArtPiece>())
        {
            p.ChangePiece(ArtManager.Instance.GetSetupByType(_currentSetup.artType).gameObject);
        }

        _spawnedPieces.Add(spawnedPiece);
    }

    // Apaga o level antigo, de tras para frente
    private void CleanSpawnedPieces()
    {
        for (int i = _spawnedPieces.Count - 1; i >= 0; i--)
        {
            Destroy(_spawnedPieces[i].gameObject);
        }

        _spawnedPieces.Clear();
        CoinsAnimatorManager.Instance.itens.Clear();
    }
}
