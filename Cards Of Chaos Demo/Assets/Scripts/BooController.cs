using System.Collections;
using System.Collections.Specialized;
using UnityEngine;
using UnityEngine.InputSystem;

public class BooController : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private GameObject cone;
    private ConeTrigger coneTrigger;
    private float angulo = 0;
    void Start()
    {
        if (player == null)
            player = GetComponent<PlayerController>();

        if (cone != null)
        {
            coneTrigger = cone.GetComponentInChildren<ConeTrigger>();
            cone.SetActive(false);
        }
    }
    public IEnumerator Boo(PlayerController.Direction direction)
    {
       //Implementar lo del cono
       Debug.Log("Atacando hacia: " + direction);
        
        switch (direction)
        {
            case PlayerController.Direction.up:
                angulo = 180f;
                break;

            case PlayerController.Direction.down:
                angulo = 0f;
                break;
            
            case PlayerController.Direction.left:
                angulo = -90f;
                break;

            case PlayerController.Direction.right:
                angulo = 90f;
                break;
        }
        cone.transform.rotation = Quaternion.Euler(0, 0, angulo);
        cone.SetActive(true);

        yield return new WaitForFixedUpdate();

        foreach (Collider2D enemigo in coneTrigger.objetivosDentro.ToArray())
        {
            if (enemigo != null)
            {
                AplicarEfectoBoo(enemigo.gameObject);
            }
        }

        // Tiempo que el cono sigue visible en pantalla
        yield return new WaitForSeconds(0.25f);

        cone.SetActive(false);
        player.BooCoroutine = null;
    }

    private void AplicarEfectoBoo(GameObject objetivo)
    {
        Debug.Log("¡Boo golpeó a: " + objetivo.name + "!");
        
        objetivo.GetComponent<PlayerController>().booCoroutine = StartCoroutine(objetivo.GetComponent<PlayerController>().AffectedWithBoo());
    }
}