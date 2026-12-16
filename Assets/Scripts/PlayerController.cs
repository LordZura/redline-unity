using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Transform Player;
    public float moveSpeed;

    // Update is called once per frame
    void Update()
    {
        MovePlayer();
    }

    private void MovePlayer(){
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = Player.position.z;
        Player.position = Vector3.MoveTowards(Player.position, mouseWorldPos, moveSpeed * Time.deltaTime);
    }
}
