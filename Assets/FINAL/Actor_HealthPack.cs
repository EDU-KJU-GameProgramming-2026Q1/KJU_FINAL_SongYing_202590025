using UnityEngine;

public class Actor_HealthPack : InterfaceBase_IItem
{
    public float healAmount = 10f;

    public override void OnAdd()
    {
        base.OnAdd();

        PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.Heal(healAmount);
            Debug.Log("HealthPack Used OnAdd: +" + healAmount);
        }

        Destroy(gameObject);
    }
}