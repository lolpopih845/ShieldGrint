using UnityEngine;

[CreateAssetMenu(menuName = "Data/ShieldStat")]
public class ShieldStatSO : ScriptableObject
{
    public float RotateSpeed = 5f;
    public float ShieldDistance = 2f;
    public float LerpSpeed = 5f;
    public Vector3 normal_col_size = new Vector3(1.5f, 1.25f, 0.2f);
    public Vector3 enlarge_col_size = new Vector3(2f, 1.5f, 0.2f);
    public float spinstartSpeed = 450f;
    public float spinDuration = 2.5f;
}
