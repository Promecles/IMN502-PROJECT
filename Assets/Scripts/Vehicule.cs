using UnityEngine;

public class Vehicule : MonoBehaviour
{
    [Header("Mouvement")]
    [SerializeField] float vitesseMinKmh = 25f;
    [SerializeField] float vitesseMaxKmh = 50f;
    [SerializeField] float distance = 80f;

    [Header("Délai avant de repartir (secondes)")]
    [SerializeField] float delaiMin = 2f;
    [SerializeField] float delaiMax = 8f;
    [SerializeField] bool delaiAuPremierDepart = true;

    Vector3 depart;
    Vector3 direction;
    float vitesseActuelle;   
    float tempsRestantAttente;
    bool enAttente;
    Renderer[] rendus;

    void Start()
    {
        depart = transform.position;
        direction = transform.forward;
        rendus = GetComponentsInChildren<Renderer>();
        ChoisirVitesse();

        if (delaiAuPremierDepart) CommencerAttente();
    }

    void Update()
    {
        if (enAttente)
        {
            tempsRestantAttente -= Time.deltaTime;
            if (tempsRestantAttente <= 0f) TerminerAttente();
            return;
        }

        transform.position += direction * vitesseActuelle * Time.deltaTime;

        if (Vector3.Distance(transform.position, depart) >= distance)
        {
            transform.position = depart;
            CommencerAttente();
        }
    }

    void ChoisirVitesse()
    {
        vitesseActuelle = Random.Range(vitesseMinKmh, vitesseMaxKmh) / 3.6f;
    }

    void CommencerAttente()
    {
        enAttente = true;
        tempsRestantAttente = Random.Range(delaiMin, delaiMax);
        AfficherModele(false);
    }

    void TerminerAttente()
    {
        enAttente = false;
        ChoisirVitesse();
        AfficherModele(true);
    }

    void AfficherModele(bool visible)
    {
        foreach (var r in rendus) r.enabled = visible;
    }
}