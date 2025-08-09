using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    public int damage = 1;
    public bool destroyOnHit = false;

    private void OnTriggerEnter(Collider other)
    {
        IDamageable target = other.GetComponent<IDamageable>();
        if (target != null)
        {
            target.TakeDamage(damage);
        }
    }

}
