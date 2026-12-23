using System.Collections.Generic;
using UnityEngine;

// Configuracao de um level: o tema e os pedacos de cenario que ele usa
[CreateAssetMenu]
public class LevelPieceSetup : ScriptableObject
{
    public ArtManager.ArtType artType;

    [Header("Pieces")]
    public List<LevelPieceBase> levelPiecesStart;
    public List<LevelPieceBase> levelPieces;
    public List<LevelPieceBase> levelPiecesEnd;

    public int piecesStartNumber = 3;
    public int piecesNumber = 5;
    public int piecesEndNumber = 1;
}
