using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CProjectile : MonoBehaviour
{
    public float mf_Speed = 10f;
    public Rigidbody mc_ProjectileRB;
    public float mf_BaseDamage = 15f;

    // Start is called before the first frame update
    void Start()
    {
        Vector3 tPlayerCenterMass = new Vector3(CPlayerManager.instance.player.transform.position.x,
                                                 CPlayerManager.instance.player.transform.position.y + 0.5f,
                                                 CPlayerManager.instance.player.transform.position.z);
        Vector3 tDirection = (tPlayerCenterMass - transform.position).normalized; // Get the player's direction
        mc_ProjectileRB.velocity = tDirection * mf_Speed;
    }

    private void OnTriggerEnter(Collider cCollider)
    {
        if(gameObject.tag == "Rock")
        {
            CAudioManager.cAudioManagerInstance.Play("Rock Throw");
        }
        
        else if(gameObject.tag == "Fireball")
        {
            CAudioManager.cAudioManagerInstance.Play("ChargeWindUp");
            CAudioManager.cAudioManagerInstance.Play("Fireball Cast");
        }

        // Debug.Log(cCollider.name + " was hit by " + this.name);
        if (cCollider.gameObject.layer != gameObject.layer)
            if (cCollider.gameObject.GetComponent<CHealth>())
            {
                cCollider.gameObject.GetComponent<CHealth>().TakeDamage(mf_BaseDamage);
                // Debug.Log(this.gameObject.name + " has struck " + cCollider.gameObject.name);
                Destroy(this.gameObject);
            }
    }


}
