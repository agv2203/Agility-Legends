using UnityEngine;

public class GuiaController : MonoBehaviour
{
    public float velocidad = 5f;
    public float radioObediencia = 3f;
    public float velocidadGiro = 180f;

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(moveX, 0, moveY) * velocidad * Time.deltaTime;
        transform.Translate(movement);
    }
}
