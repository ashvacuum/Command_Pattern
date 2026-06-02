using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveAmount = 1f;

    public void MoveLeft()
    {
        transform.position += Vector3.left * moveAmount;
    }
    public void MoveRight()
    {
        transform.position += Vector3.right * moveAmount;
    }
    public void Jump()
    {
        Debug.Log("JUMP");
    }
    public void Attack()
    {
        Debug.Log("ATTACK");
    }


}
