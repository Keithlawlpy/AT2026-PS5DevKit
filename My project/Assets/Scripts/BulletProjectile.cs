using UnityEngine;

public class BulletProjectile : MonoBehaviour
{
    private Rigidbody bulletRigidbody;
    private Third_person_hapatics hapticsController;
    [SerializeField] private float speed = 10f;

    public void Initialize(Third_person_hapatics haptics)
    {
        hapticsController = haptics;
    }

    private void Awake()
    {

        bulletRigidbody = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        bulletRigidbody.linearVelocity = transform.forward * speed; 
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log ("Bullet collided with:" + other.name);
        string materialTag = other.tag;

        if (materialTag == "Marble" || materialTag == "Glass" || materialTag == "Metal")
        {
            hapticsController?.TriggerImpactHaptics(materialTag);
            Debug.Log($"Bullet hit {materialTag}!");
        }

        Destroy(gameObject);
    }

}
