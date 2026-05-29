using UnityEngine;

public class DieuKhien : MonoBehaviour   
{
    public float tocDo = 5.0f;

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        Vector2 huongDi = new Vector2(moveX, moveY);
        transform.Translate(huongDi * tocDo * Time.deltaTime);
    }
}