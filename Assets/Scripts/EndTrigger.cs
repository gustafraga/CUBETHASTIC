using UnityEngine;

public class EndTrigger : MonoBehaviour
{
    public GameManager game;

    void OnTriggerEnter(Collider other)
    {
        game.CompleteLevel();
    }
}