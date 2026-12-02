using System;
using UnityEngine;

[CreateAssetMenu(fileName = "PuzzleDifficulty", menuName = "ScriptableObjects/PuzzleDifficulty")]
public class PuzzleDifficulty : ScriptableObject, IDifficulty {
    [Header("Difficulty Settings")]
    [SerializeField] string difficultyName = "Default";

    public Difficulty difficulty = Difficulty.Easy;

    [Header("Game settings")]
    [Tooltip("The amount of pieces in the puzzle")]
    public Vector2Int dimensions = new(2, 2);

    public Type type => typeof(PuzzleDifficulty);
    public Difficulty Difficulty => difficulty;
    public Variant Variant => Variant.Puzzles;
    public string Name => difficultyName;
    public int ItemTypes => 0;
    public int TargetTypes => 0;
}