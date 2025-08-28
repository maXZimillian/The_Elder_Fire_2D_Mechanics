using UnityEngine;

public class Portal : MonoBehaviour
{
    public GameObject PortalPoint;

    public bool Active;

    // Start is called before the first frame update
    void Start()
    {
        Active = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (Active)
        {
            PortalPoint.SendMessage("Shutdown");
            other.transform.position = PortalPoint.transform.position;
            other.GetComponent<Rigidbody2D>().velocity =
                new Vector2(other.GetComponent<Rigidbody2D>().velocity.y,
                    other.GetComponent<Rigidbody2D>().velocity.x);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Active = true;
    }

    private void Shutdown()
    {
        Active = false;
    }
}
