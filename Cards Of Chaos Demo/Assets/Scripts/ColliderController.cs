using UnityEngine;
using System.Collections.Generic;

public class ConeTrigger : MonoBehaviour
{
    public List<Collider2D> objetivosDentro = new List<Collider2D>();
    [SerializeField] private PlayerController player;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null && !objetivosDentro.Contains(other) && 
        other.GetComponent<PlayerController>() != player)
        {
            objetivosDentro.Add(other);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (objetivosDentro.Contains(other))
        {
            objetivosDentro.Remove(other);
        }
    }

    private void OnDisable()
    {
        objetivosDentro.Clear();
    }
}
