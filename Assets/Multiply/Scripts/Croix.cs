using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Croix : MonoBehaviour
{
    [Header("Réglages de la croix")]
    public GameObject briquePrefab;
    public int longueur = 6;

    [Header("Temps")]
    public float delaiEntreCubes = 0.25f;
    public float delaiAvantExplosion = 5f;

    [Header("Explosion")]
    public float forceExplosion = 10f;

    private bool constructionLancee = false;
    private List<Rigidbody> briquesColorees = new List<Rigidbody>();

    // Lancement avec la touche S
    void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.sKey.wasPressedThisFrame && constructionLancee == false)
        {
            constructionLancee = true;
            StartCoroutine(ConstruireCroix());
        }
    }

    // Construction cube par cube, puis explosion
    IEnumerator ConstruireCroix()
    {
        if (briquePrefab == null)
        {
            Debug.LogError("Le prefab Brique n'est pas renseigné dans l'Inspector !");
            yield break;
        }

        float decalage = (longueur - 1) / 2f;

        for (int x = 0; x < longueur; x++)
        {
            for (int y = 0; y < longueur; y++)
            {
                // Cubes sur les deux diagonales
                if (x == y || x + y == longueur - 1)
                {
                    Vector3 position = transform.position + new Vector3(x - decalage, y + 0.5f, 0);

                    GameObject brique = Instantiate(briquePrefab, position, Quaternion.identity);
                    brique.transform.parent = transform;

                    // Bouts de branches
                    bool xAuBord = (x == 0 || x == longueur - 1);
                    bool yAuBord = (y == 0 || y == longueur - 1);

                    if (xAuBord && yAuBord)
                    {
                        ColorerBrique(brique);
                        AjouterPhysique(brique);
                    }

                    yield return new WaitForSeconds(delaiEntreCubes);
                }
            }
        }

        yield return new WaitForSeconds(delaiAvantExplosion);
        Exploser();
    }

    // Couleur aléatoire
    void ColorerBrique(GameObject brique)
    {
        Color couleurAleatoire = new Color(Random.value, Random.value, Random.value);
        brique.GetComponent<Renderer>().material.color = couleurAleatoire;
    }

    // Physique sans gravité
    void AjouterPhysique(GameObject brique)
    {
        Rigidbody corps = brique.AddComponent<Rigidbody>();
        corps.useGravity = false;
        briquesColorees.Add(corps);
    }

    // Explosion depuis le centre de la croix
    void Exploser()
    {
        Vector3 centre = transform.position + new Vector3(0, longueur / 2f, 0);
        float rayon = longueur * 2f;

        foreach (Rigidbody corps in briquesColorees)
        {
            corps.AddExplosionForce(forceExplosion, centre, rayon, 0f, ForceMode.Impulse);
        }

        Debug.Log("Explosion ! " + briquesColorees.Count + " cubes projetés.");
    }
}