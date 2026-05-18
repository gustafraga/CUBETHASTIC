using UnityEngine;

public class playerColision : MonoBehaviour {

    public playerMovement movement;

    void OnCollisionEnter (Collision collisionInfo) {
        if (collisionInfo.collider.tag == "Obstacle")
        {
            movement.enabled = false;
            FindObjectOfType<GameManager>().EndGame();
       }
    }
        
    
}
