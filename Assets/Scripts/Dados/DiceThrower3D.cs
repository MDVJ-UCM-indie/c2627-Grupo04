using System.Collections;
using UnityEngine;

public enum DiceRollMode
{
    Physics,   // los dados ruedan con física y se lee la cara de arriba
    Scripted   // el resultado se decide antes y los dados se animan hasta mostrarlo
}

public class DiceThrower3D : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private DiceRoller roller;
    [SerializeField] private Dice3D pieceDie;
    [SerializeField] private Dice3D movesDie;

    [Tooltip("Centro de la superficie del suelo de la bandeja (nivelada). Su eje Z (forward) marca la dirección del lanzamiento.")]
    [SerializeField] private Transform tray;

    [Header("Modo")]
    [SerializeField] private DiceRollMode mode = DiceRollMode.Physics;

    [Header("Lanzamiento")]
    [SerializeField] private float spawnHeight = 2.5f;
    [Tooltip("Cuánto hacia atrás del centro empiezan los dados.")]
    [SerializeField] private float spawnDistance = 2f;
    [SerializeField] private float diceSpacing = 1.5f;
    [SerializeField] private float throwSpeed = 6f;
    [SerializeField] private float spinSpeed = 20f;

    [Header("Física: protección contra atascos")]
    [Tooltip("Segundos máximos esperando a que los dados se paren.")]
    [SerializeField] private float settleTimeout = 5f;
    [Tooltip("Intentos de física antes de resolver con el modo guionizado.")]
    [SerializeField] private int maxAttempts = 3;
    [Tooltip("Si un dado baja más que esto por debajo de la bandeja, se considera perdido.")]
    [SerializeField] private float fallLimit = 3f;

    [Header("Guionizado")]
    [SerializeField] private float scriptedDuration = 1.3f;
    [SerializeField] private float bounceHeight = 0.8f;
    [SerializeField] private float spinDegrees = 900f;

    // Para enlazar con un Toggle de UI (OnValueChanged(bool))
    public void SetPhysicsMode(bool physics) =>
        mode = physics ? DiceRollMode.Physics : DiceRollMode.Scripted;

    private void OnEnable()
    {
        roller.IsHandledExternally = true;
        roller.OnRollStarted += HandleRollStarted;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (roller == null) return;

        roller.OnRollStarted -= HandleRollStarted;
        roller.IsHandledExternally = false;
        roller.Cancel();
    }

    private void HandleRollStarted()
    {
        StartCoroutine(mode == DiceRollMode.Physics ? RollPhysics() : RollScripted());
    }

    // Física

    private IEnumerator RollPhysics()
    {
        bool pieceOk = false;
        bool movesOk = false;

        for (int attempt = 1; attempt <= maxAttempts && !(pieceOk && movesOk); attempt++)
        {
            // Solo se vuelve a lanzar el dado que falló; el que ya está bien queda congelado
            if (!pieceOk) pieceDie.Throw(SpawnPos(0), ThrowDirection, throwSpeed, spinSpeed);
            if (!movesOk) movesDie.Throw(SpawnPos(1), ThrowDirection, throwSpeed, spinSpeed);

            yield return WaitSettled();

            pieceOk = TryAccept(pieceDie);
            movesOk = TryAccept(movesDie);

            if (!(pieceOk && movesOk))
                Debug.Log($"Dados: intento {attempt} fallido (piece: {pieceOk}, moves: {movesOk}).");
        }

        if (!(pieceOk && movesOk))
        {
            Debug.LogWarning("Dados atascados tras varios intentos: se resuelve con el modo guionizado.");
            yield return RollScripted();
            yield break;
        }

        var piece = (Constants.PieceType)(pieceDie.TopValue - 1);
        roller.Complete(new DiceResult(piece, movesDie.TopValue));
    }

    private IEnumerator WaitSettled()
    {
        float t = 0f;
        while (t < settleTimeout)
        {
            t += Time.deltaTime;
            if (IsDone(pieceDie) && IsDone(movesDie)) yield break;
            yield return null;
        }
    }

    private bool IsDone(Dice3D die) => die.IsSettled || OutOfBounds(die);

    private bool TryAccept(Dice3D die)
    {
        if (!die.IsSettled || OutOfBounds(die) || !die.IsFlat) return false;
        die.Freeze();
        return true;
    }

    private bool OutOfBounds(Dice3D die) =>
        die.transform.position.y < tray.position.y - fallLimit;

    // Guionizado

    private IEnumerator RollScripted()
    {
        DiceResult result = roller.GenerateResult();

        Coroutine a = StartCoroutine(pieceDie.PlayScripted(
            (int)result.PieceType + 1, SpawnPos(0), RestPos(pieceDie, 0),
            scriptedDuration, bounceHeight, spinDegrees));

        Coroutine b = StartCoroutine(movesDie.PlayScripted(
            result.Moves, SpawnPos(1), RestPos(movesDie, 1),
            scriptedDuration, bounceHeight, spinDegrees));

        yield return a;
        yield return b;

        roller.Complete(result);
    }

    // Posiciones

    private Vector3 ThrowDirection => tray.forward + Vector3.down * 0.15f;

    private Vector3 SlotOffset(int slot) =>
        tray.right * ((slot == 0 ? -1f : 1f) * diceSpacing * 0.5f);

    private Vector3 SpawnPos(int slot) =>
        tray.position + SlotOffset(slot) - tray.forward * spawnDistance + Vector3.up * spawnHeight;

    private Vector3 RestPos(Dice3D die, int slot) =>
        tray.position + SlotOffset(slot) + Vector3.up * die.HalfSize;
}