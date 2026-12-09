using System.Collections;
using TMPro;
using UnityEngine;

public enum DiceFaceStyle { Numbers, PieceInitials }

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class Dice3D : MonoBehaviour
{
    //Ejes: +Y, -Y, +X, -X, +Z, -Z
    private static readonly Vector3[] LocalAxes = { Vector3.up, Vector3.down, Vector3.right, Vector3.left, Vector3.forward, Vector3.back };

    [Header("Caras")]
    [SerializeField] private DiceFaceStyle faceStyle = DiceFaceStyle.Numbers;

    [Tooltip("Valor (1-6) de cada cara en el orden: +Y, -Y, +X, -X, +Z, -Z. Las caras opuestas suman 7.")]
    [SerializeField] private int[] faceValues = { 1, 6, 2, 5, 3, 4 };

    [Header("Detección de reposo")]
    [SerializeField] private float settleSpeed = 0.1f;
    [SerializeField] private float settleTime = 0.4f;

    [Tooltip("1 = cara perfectamente horizontal. Por debajo de este valor el dado está 'cojo'.")]
    [Range(0.8f, 1f)]
    [SerializeField] private float flatThreshold = 0.95f;

    private Rigidbody rb;
    private BoxCollider box;
    private float stillTimer;

    //Mitad de la arista del cubo en unidades de mundo
    public float HalfSize => box.size.x * 0.5f * transform.lossyScale.x;

    //True si lleva un rato quieto (o está congelado)
    public bool IsSettled => rb.isKinematic || stillTimer >= settleTime;

    //True si una cara está horizontal hacia arriba
    public bool IsFlat {
        get { ReadTopValue(out float alignment); return alignment >= flatThreshold; }
    }

    //Valor de la cara que mira hacia arriba
    public int TopValue => ReadTopValue(out _);

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        box = GetComponent<BoxCollider>();
        rb.maxAngularVelocity = 50f; // por defecto 7: los dados girarían poco
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; // evita atravesar el suelo
    }

    private void Update()
    {
        if (rb.isKinematic) return;

        float limit = settleSpeed * settleSpeed;
        bool still = rb.linearVelocity.sqrMagnitude < limit && rb.angularVelocity.sqrMagnitude < limit;
        stillTimer = still ? stillTimer + Time.deltaTime : 0f;
    }

    // --Física--

    public void Throw(Vector3 position, Vector3 direction, float speed, float spin){
        rb.isKinematic = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.SetPositionAndRotation(position, Random.rotationUniform);

        Vector3 dir = (direction + Random.insideUnitSphere * 0.25f).normalized;
        rb.AddForce(dir * speed, ForceMode.VelocityChange);
        rb.AddTorque(Random.onUnitSphere * spin, ForceMode.VelocityChange);

        stillTimer = 0f;
    }

    // Lo deja inmóvil para que nada lo mueva (ni el otro dado al reintentar)
    public void Freeze() {
        if (rb.isKinematic) return;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
    }

    //Devuelve el valor de la cara de arriba y lo alineada que está (1 = plana)
    public int ReadTopValue(out float alignment) {
        int best = 0;
        float bestDot = -2f;

        for (int i = 0; i < LocalAxes.Length; i++) {
            float dot = Vector3.Dot(transform.TransformDirection(LocalAxes[i]), Vector3.up);
            if (dot > bestDot) {
                bestDot = dot;
                best = i;
            }
        }

        alignment = bestDot;
        return faceValues[best];
    }

    // -- Guionizado --

    public IEnumerator PlayScripted(int targetValue, Vector3 start, Vector3 end,
                                    float duration, float bounceHeight, float spinDegrees)
    {
        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.None;

        int faceIndex = System.Array.IndexOf(faceValues, targetValue);
        if (faceIndex < 0)
        {
            Debug.LogError($"{name}: el dado no tiene ninguna cara con valor {targetValue}.");
            faceIndex = 0;
        }

        Quaternion faceUp = Quaternion.FromToRotation(LocalAxes[faceIndex], Vector3.up);
        Quaternion finalRot = Quaternion.AngleAxis(Random.Range(0f, 360f), Vector3.up) * faceUp;

        Vector3 spinAxis = Random.onUnitSphere;
        float spin = Random.Range(0.7f, 1f) * spinDegrees;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float k = Mathf.Clamp01(elapsed / duration);
            float ease = 1f - Mathf.Pow(1f - k, 3f); // frena al final

            Vector3 pos = Vector3.Lerp(start, end, ease);
            pos.y += bounceHeight * Mathf.Abs(Mathf.Sin(k * Mathf.PI * 2.5f)) * (1f - k);
            Quaternion rot = Quaternion.AngleAxis(spin * (1f - ease), spinAxis) * finalRot;

            transform.SetPositionAndRotation(pos, rot);
            yield return null;
        }

        transform.SetPositionAndRotation(end, finalRot);
    }

    // Etiquetas
    [ContextMenu("Generar etiquetas de las caras")]
    private void GenerateLabels()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name.StartsWith("Label_")) DestroyImmediate(child.gameObject);
        }

        float offset = GetComponent<BoxCollider>().size.x * 0.5f + 0.005f;

        for (int i = 0; i < LocalAxes.Length; i++) {
            Vector3 n = LocalAxes[i];

            var go = new GameObject($"Label_{i}");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = n * offset;
            // El texto se lee desde el lado -Z, así que su forward apunta hacia dentro del cubo
            go.transform.localRotation = Quaternion.LookRotation(-n, Mathf.Abs(n.y) > 0.9f ? Vector3.forward : Vector3.up);

            var tmp = go.AddComponent<TextMeshPro>();
            tmp.text = LabelFor(faceValues[i]);
            tmp.fontSize = 6;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.black;
            tmp.rectTransform.sizeDelta = new Vector2(1f, 1f);
        }
    }

    private string LabelFor(int value)
    {
        if (faceStyle == DiceFaceStyle.Numbers) return value.ToString();

        switch ((Constants.PieceType)(value - 1))
        {
            case Constants.PieceType.Pawn:   return "P";
            case Constants.PieceType.Knight: return "N";
            case Constants.PieceType.Bishop: return "B";
            case Constants.PieceType.Rook:   return "R";
            case Constants.PieceType.Queen:  return "Q";
            case Constants.PieceType.King:   return "K";
            default:                         return "?";
        }
    }
}