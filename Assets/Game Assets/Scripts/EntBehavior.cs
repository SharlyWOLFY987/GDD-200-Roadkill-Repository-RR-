using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assemblies;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;
using static UnityEngine.LowLevelPhysics2D.PhysicsLayers;

public class EntBehavior : MonoBehaviour
{
    // variables for moving, rotation, and moving to player speed
    public float moveSpeed;
    public float moveToPlayerSpeed;
    public float lookRotationSpeed;
    public float rotationSpeed;
    public bool isIdle;

    //transform that entity moves towards 
    public Transform Player;
    public bool isTrigger;

    //transform that entity rotate towards 
    public Transform lookPlayer;

    public bool isWaiting;
    public bool isLookingAtPlayer;
    public bool isAttacking;
    public GameObject entityTest;

    // all the transforms where the player will move towards
    public Transform locationOne;
    public Transform locationTwo;
    public Transform locationThree;

    // all the transforms where the player will be rotating
    public Transform locationOneBody;
    public Transform locationTwoBody;
    public Transform locationThreeBody;

    public bool isApproachingCar;
    public bool isMoving;
    public bool moveToLocationOne;
    public bool moveToLocationTwo;
    public bool moveToLocationThree;

    //Stuff for ent disengaging
    [SerializeField] private NavigationController Nav;
    private bool hasDespawned = false;
    private bool hasAttacked;

    //Window Damage
    [SerializeField] private GameManager gameManager;
    private bool hasRan;

    //Animation Things
    [SerializeField] private Animator animator;//change speed with animator.speed = xf
    [SerializeField] private Transform entVisual;

    //Sorting
    [SerializeField] private CryptidSortingLayerTesting sortLayer;
    //public Transform b;
    //public Transform c;
    public float result;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isMoving = true;
        moveToLocationOne = true;
        isLookingAtPlayer = false;

        isApproachingCar = false; // used for screen shake
        //result = Vector3.Distance(b.position, c.position);
    }

    void Update()
    {
        lookingAtPlayer();
        EntityMovement();
        FacePlayer();
        UpdateAnimations();
        SortingLayer();

        //Debug.Log($"Moving: {isMoving}, Idle: {isIdle}, Attacking: {isAttacking}");

        if (Nav == null)
        {
            return;
        }
        if (Nav.currentLocation != "roadside" && !hasDespawned && hasAttacked)
        {
            DespawnEnt();
            hasDespawned = true;
            hasRan = false;
            hasAttacked = false;
        }

        if (Nav.currentLocation == "roadside")
        {
            hasDespawned = false;
        }
    }


    void EntityMovement()
    {
        if (isTrigger)
            return;

        if (!isMoving)
            return;

        // Move to Location 1
        if (moveToLocationOne)
        {
            Debug.Log("1st Running");
            transform.position = Vector3.MoveTowards(
                transform.position,
                locationOne.position,
                moveSpeed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, locationOne.position) < 0.1f)
            {
                Debug.Log("2nd Running");

                //transform.rotation = Quaternion.Euler(0, 180, 0);
                StartCoroutine(moveRoutine());

                moveToLocationOne = false;
                moveToLocationTwo = true;
                moveToLocationThree = false;
            }
        }

        // Move to Location 2
        else if (moveToLocationTwo)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                locationTwo.position,
                moveSpeed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, locationTwo.position) < 0.1f)
            {
                StartCoroutine(moveRoutine());

                moveToLocationOne = false;
                moveToLocationTwo = false;
                moveToLocationThree = true;
            }
        }

        // Move to Location 3
        else if (moveToLocationThree)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                locationThree.position,
                moveSpeed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, locationThree.position) < 0.1f)
            {
                //transform.rotation = Quaternion.Euler(0, 0, 0);
                StartCoroutine(moveRoutine());

                moveToLocationOne = true;
                moveToLocationTwo = false;
                moveToLocationThree = false;
            }
        }
    }


    // function for object rotating towards the player
    void lookingAtPlayer()
    {
        isLookingAtPlayer = isTrigger;
        Debug.Log("Looking at player");

        if (isLookingAtPlayer)
        {
            hasAttacked = true;
            Vector3 targetPosition = Player.position;
            targetPosition.y = transform.position.y;

            float distance = Vector3.Distance(transform.position, targetPosition);

            if (distance > 1f)
            {
                // Keep chasing
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    targetPosition,
                    moveToPlayerSpeed * Time.deltaTime
                );
                isApproachingCar = true;
                animator.speed = 2f;//this is the mulitplier for running to attack
            }
            else if (!hasRan)
            {
                animator.speed = 1f;

                // Ent has reached the car
                StartCoroutine(Attack());
                hasRan = true;
                isApproachingCar = false; // Chuck - the cryptid is no longer chasing the car
            }
        }
    }

    void FacePlayer()
    {
        Vector3 direction = lookPlayer.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction); //* Quaternion.Euler(0f, 180f, 0f);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            lookRotationSpeed * Time.deltaTime
        );
    }
    /*void FacePlayer()
    {
        Vector3 targetPosition = Player.position;
        targetPosition.y = transform.position.y;
        // Rotate towards player
        Vector3 direction = targetPosition - transform.position;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                lookRotationSpeed * Time.deltaTime
            );
            Debug.Log(transform.eulerAngles);
        }
    }*/
    // checks if entity has entered a collider
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PlayerCollide"))
        {
            entityTest.SetActive(true);
        }
    }
    IEnumerator moveRoutine()
    {
        isIdle = true;
        isMoving = false;
        yield return new WaitForSeconds(7);
        isIdle = false;
        isMoving = true;
    }
    public void DespawnEnt()
    {
        gameManager.entSpawned = false; // Chuck, lets the game manager know that the ent has despawned
        isApproachingCar = false; // here because the line to disable the boolean doesn't work while the Ent is disabled
        entityTest.SetActive(false);

        // Reset behavior
        isLookingAtPlayer = false;
        isMoving = false;

        moveToLocationOne = false;
        moveToLocationTwo = false;
        moveToLocationThree = false;

        // Optional: move it back to its starting position
        transform.position = locationOne.position;
    }
    public void SpawnEnt()
    {
        entityTest.SetActive(true);

        transform.position = locationOne.position;

        isMoving = true;
        isLookingAtPlayer = false;

        moveToLocationOne = true;
        moveToLocationTwo = false;
        moveToLocationThree = false;
    }
    private void OnEnable()
    {
        isTrigger = false;
    }
    public IEnumerator Attack()
    {
        isAttacking = true;
        yield return new WaitForSeconds(6.5f);
        isAttacking = false;

        gameManager.carDamage++;

        isTrigger = false;     // stop chasing
        hasRan = false;        // allow future attacks
        StartCoroutine(Retreat());
        // If we would like to DespawnEnt();
    }
    IEnumerator Retreat()
    {
        float retreatTime = 3f;

        while (retreatTime > 0)
        {
            Vector3 directionAway =
                (transform.position - Player.position).normalized;
            directionAway.y = 0f;
            directionAway.Normalize();

            transform.position += directionAway *
                                  moveToPlayerSpeed *
                                  Time.deltaTime;

            retreatTime -= Time.deltaTime;

            yield return null;
        }

        // Resume patrol
        isMoving = true;

        moveToLocationOne = true;
        moveToLocationTwo = false;
        moveToLocationThree = false;
    }
    void SortingLayer()
    {
        float distance =
        Vector3.Distance(Player.position, entVisual.position);

        if (distance < 40)
        {
            Debug.Log("closeRing");
            sortLayer.SetSortingLayer(sortLayer.closeRing);
        }
        else if (distance < 60)
        {
            Debug.Log("midRing");
            sortLayer.SetSortingLayer(sortLayer.midRing);
        }
        else if (distance > 60) 
        {
            Debug.Log("frRing");
            sortLayer.SetSortingLayer(sortLayer.farRing);
        }
    }
    void UpdateAnimations()
    {
        animator.SetBool("IsMoving", isMoving);
        animator.SetBool("IsIdle", isIdle);
        animator.SetBool("IsAttacking", isAttacking);

    }
    
}
