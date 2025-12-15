using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowBowScript : MonoBehaviour
{
    private Rigidbody myBody;

    public float speed = 30f;

    public float deactivateTimer = 3f;

    public float damage = 50f;

    void Awake()
    {
        myBody = GetComponent<Rigidbody>();
    }

    void Start()
    {
        Invoke("DeactivateGameObject", deactivateTimer);
    }

    public void Launch(Camera mainCamera)
    {
        if (mainCamera == null) return;
        myBody.velocity = mainCamera.transform.forward * speed;
        transform.LookAt(transform.position + myBody.velocity);
    }

    void DeactivateGameObject()
    {
        if (gameObject.activeInHierarchy)
            gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider target)
    {
        if (target.CompareTag(Tags.ENEMY_TAG))
        {
            // Use GetComponentInParent instead of GetComponent
            var h = target.GetComponentInParent<HealthScript>();
            if (h != null)
            {
                h.ApplyDamage(damage);
                Debug.Log("Arrow hit: " + target.name);
            }
            gameObject.SetActive(false);
        }
        else
        {
            // Arrow sticks to wall
            myBody.velocity = Vector3.zero;
            myBody.isKinematic = true;
            transform.parent = target.transform;
            Invoke("DeactivateGameObject", 2f);
        }
    }
}
