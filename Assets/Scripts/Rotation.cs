using UnityEngine;

public class rotation : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 100f;
    [SerializeField] public Transform Objet;

    private void Update()
    {
        Objet.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }
}