using UnityEngine;

public class BatmobileController : MonoBehaviour
{
    public float normalSpeed = 5f;
    public float boostSpeed = 9f;
    public float rotationSpeed = 180f;

    void Update()
    {
        float speed = Input.GetKey(KeyCode.LeftShift) ? boostSpeed : normalSpeed;

        float move = Input.GetAxis("Vertical") * speed * Time.deltaTime;
        float turn = -Input.GetAxis("Horizontal") * rotationSpeed * Time.deltaTime;

        transform.Translate(Vector3.right * move);
        transform.Rotate(Vector3.forward * turn);
    }
}
