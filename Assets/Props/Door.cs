using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] public Color lockColor;
    [SerializeField] bool handleOnLeft;
    [SerializeField] bool needHingeRelocation;

    private float speed = 100f;
    private float openRotation = 90f;
    private float closedRotation = 0f;
    private Vector3 hingePosition;

    private float currentRotation = 0f;
    private bool isOpening = false;
    private bool isClosing = false;
    private bool closed = true;
    private void Start()
    {
        UpdateColor();
        hingePosition = transform.position;
        //El mesh de algunas puertas esta volteado y necesitan redefinir el eje de giro
        if (needHingeRelocation || handleOnLeft)
        {
            Renderer rend = GetComponent<Renderer>();
            float doorWidth = rend.bounds.size.x;
            if (handleOnLeft)
            {
                hingePosition += transform.right * doorWidth;
            }
            else
            {
                hingePosition -= transform.right * doorWidth;
            }
        }
    }

    private void UpdateColor()
    {
        if (lockColor == Color.black)
            return;
        //Las puertas de colores brillan
        Material mat = GetComponent<Renderer>().material;
        mat.color = lockColor;
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", lockColor * 2f);
    }
    private void Update()
    {
        if (isOpening)
        {
            float delta = speed * Time.deltaTime;
            float direction = handleOnLeft ? 1f : -1f;
            transform.RotateAround(hingePosition, Vector3.up, direction * delta);

            currentRotation += delta;
            if (currentRotation >= openRotation)
            {
                isOpening = false;
                closed = false;
            }
            return;
        }

        if (isClosing)
        {
            float delta = speed * Time.deltaTime;
            float direction = handleOnLeft ? -1f : 1f;
            transform.RotateAround(hingePosition, Vector3.up, direction * delta);

            currentRotation -= delta;
            if (currentRotation <= closedRotation)
            {
                isClosing = false;
                closed = true;
            }
            return;
        }
    }

    public void ToggleDoor()
    {
        //No se permite interactuar de nuevo con una puerta mientras se esta moviendo
        if (isClosing || isOpening)
        {
            return;
        }

        if (closed)
        {
            isOpening = true;
        }

        else
        {
            isClosing = true;
        }
    }
}
