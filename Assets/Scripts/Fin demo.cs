using UnityEngine;

public class finDemo : MonoBehaviour
{
    [SerializeField] private string tagCanvasFinDemo = "FinDemoUI";
    private GameObject[] canvasFinDemo;
    private bool demoTerminee = false;

    private void Awake()
    {
        canvasFinDemo = GameObject.FindGameObjectsWithTag(tagCanvasFinDemo);

        foreach (GameObject canvas in canvasFinDemo)
        {
            canvas.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (demoTerminee) return;

        Debug.Log("Collision détectée avec : " + other.name);

        if (other.transform.root.CompareTag("FinDemo"))
        {
            demoTerminee = true;
            Debug.Log("FIN DE LA DEMO !");

            foreach (GameObject canvas in canvasFinDemo)
            {
                if (canvas != null)
                {
                    canvas.SetActive(true);
                }
            }
        }
    }
}