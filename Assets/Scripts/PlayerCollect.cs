using UnityEngine;

namespace GlosColGames
{
    // Put this on the player. Any object tagged "Pickup" that the player
    // touches disappears and adds 1 to the count.
    public class PlayerCollect : MonoBehaviour
    {
        public int count = 0;

        // Called automatically when the CharacterController touches a collider
        void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (hit.gameObject.CompareTag("Pickup"))
            {
                count++;
                Debug.Log("Cubes collected: " + count);
                Destroy(hit.gameObject);
            }
        }
    }
}