using UnityEngine;

public abstract class BaseHeroState
{
    public abstract void EnterState(heroController player);
    public abstract void Update(heroController player);
    public abstract void FixedUpdate(heroController player);
    public abstract void OnCollisionEnter2D(heroController player,Collision2D other);
    public abstract void OnCollisionExit2D(heroController player, Collision2D other);
    public abstract void OnTriggerEnter2D(heroController player,Collider2D other);
    public abstract void OnTriggerExit2D(heroController player, Collider2D other);
    public abstract void OnTriggerStay2D(heroController player, Collider2D other);
}
