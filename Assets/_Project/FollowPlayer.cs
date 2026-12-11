using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -7f);

    void LateUpdate()
    {
        transform.position = player.transform.position
            + offset;
    }
}
