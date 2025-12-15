using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackScript : MonoBehaviour
{
    public float damage = 2f;
    public float radius = 1f;
    public LayerMask layerMask;

    void Update()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius, layerMask);

        Debug.Log($"Found {hits.Length} colliders");

        foreach (Collider hit in hits)
        {
            Debug.Log($"Hit: {hit.gameObject.name}, Layer: {LayerMask.LayerToName(hit.gameObject.layer)}");

            var h = hit.GetComponentInParent<HealthScript>();
            if (h != null)
            {
                Debug.Log($"HealthScript found on: {h.gameObject.name}");
                h.ApplyDamage(damage);
            }
            else
            {
                Debug.LogWarning($"NO HealthScript found for: {hit.gameObject.name}");
            }
        }
    }
}