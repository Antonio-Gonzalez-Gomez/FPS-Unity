using System.Collections.Generic;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [SerializeField] float shootingPeriod;
    [SerializeField] float shootingDamage;
    [SerializeField] CinemachineCamera cam;
    [Header("UI")]
    [SerializeField] InfoUI infoUI;
    [SerializeField] GameOverUI gameOverUI;
    [Header("Controls")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference aim;
    [SerializeField] InputActionReference shoot;
    [SerializeField] InputActionReference interact;

    public HashSet<Color> llaves;
    private CharacterController characterController;
    private Animator animator;

    void Start()
    {
        llaves = new HashSet<Color>();
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        move.action.Enable();
        aim.action.Enable();
        shoot.action.Enable();
        interact.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        aim.action.started += OnAim;
        aim.action.performed += OnAim;
        aim.action.canceled += OnAim;

        interact.action.started += OnInteract;
        interact.action.performed += OnInteract;
        interact.action.canceled += OnInteract;
    }
    private void OnMove(InputAction.CallbackContext context)
    {
        rawMove = context.ReadValue<Vector2>();
    }
    private void OnAim(InputAction.CallbackContext context)
    {
        rawAim = context.ReadValue<float>();
    }

    private void Shoot()
    {
        Ray ray = new Ray(
            cam.transform.position,
            cam.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, 200f)) {
            EnemyCollider collider = hit.transform.GetComponent<EnemyCollider>();
            if (collider != null)
            {
                collider.TakeDamage(shootingDamage);
            }
        }

        animator.SetTrigger("TriggerShoot");
    }

    private bool CheckLlaves(Color doorColor)
    {
        //Una puerta negra implica que no esta bloqueada
        if (doorColor == Color.black)
            return true;
        //El resto de puertas requieren una llave
        if (llaves.Contains(doorColor))
            return true;

        infoUI.ShowInfoMessage("Door is locked, you need a key of its color!");
        return false;
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        Ray ray = new Ray(
            cam.transform.position,
            cam.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, 1f, LayerMask.GetMask("Interact")))
        {
            Door door = hit.transform.GetComponent<Door>();
            if (door != null)
            {
                if (CheckLlaves(door.lockColor))
                    door.ToggleDoor();
                return;
            }

            if (hit.collider.CompareTag("RedKey"))
            {
                llaves.Add(Color.red);
                Destroy(hit.collider.transform.root.gameObject);
                infoUI.ShowInfoMessage("Red key obtained! Seek the green one in the top floor...");
                return;
            }

            if (hit.collider.CompareTag("GreenKey"))
            {
                llaves.Add(Color.green);
                Destroy(hit.collider.transform.root.gameObject);
                infoUI.ShowInfoMessage("Green key obtained! Seek the blue one in the basement...");
                return;
            }

            if (hit.collider.CompareTag("BlueKey"))
            {
                llaves.Add(Color.blue);
                Destroy(hit.collider.transform.root.gameObject);
                infoUI.ShowInfoMessage("All keys obtained! Escape the asylum through the main door!");
                return;
            }

            if (hit.collider.CompareTag("Finish"))
            {
                if (llaves.Count == 3)
                    gameOverUI.ShowWin();
                else
                    infoUI.ShowInfoMessage("Door locked! Collect the 3 keys to exit...");
            }
        }
    }

    private Vector2 rawMove = Vector2.zero;
    private float shotCooldown = 0f;
    private float sensitivity = 10f;
    private float rawAim = 0f;
    void Update()
    {
        shotCooldown -= Time.deltaTime;
        if (shoot.action.IsPressed() && shotCooldown <= 0f)
        {
            Shoot();
            shotCooldown = shootingPeriod;
        }

        //Solamente se controla la rotacion horizontal, la camara ya aplica el vertical (tilt)
        float panRotation = rawAim * sensitivity * Time.deltaTime;
        transform.Rotate(Vector3.up * panRotation);
        
        Vector3 globalMoveDirection = transform.forward * rawMove.y + transform.right * rawMove.x;
        Vector3 globalVelocity = globalMoveDirection.normalized * moveSpeed * Time.deltaTime;

        if (rawMove.magnitude == 0f)
        {
            animator.SetBool("IsMoving", false);
        }
        else
        {
            animator.SetBool("IsMoving", true);
        }

        //El metodo characterController.isGrounded da problemas, se usa un raycast
        bool isGrounded = Physics.Raycast(transform.position, Vector3.down, 0.2f, LayerMask.GetMask("Enviroment"));
        if (!isGrounded)
        {
            //Si el jugador esta en el aire, se aplica gravedad
            float fallSpeed = characterController.velocity.y - 20f * Time.deltaTime;
            globalVelocity += Vector3.up * fallSpeed * Time.deltaTime;
        }

        characterController.Move(globalVelocity);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("EnemyCollider"))
        {
            gameOverUI.ShowGameOver();
        }
    }

}
