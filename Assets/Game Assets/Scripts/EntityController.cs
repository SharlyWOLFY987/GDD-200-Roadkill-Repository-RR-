using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class EntityController : MonoBehaviour
{
    public CarHorn carHornScript;
    public Animator deerManAnim;
    public CryptidSortingLayerTesting sortingLayerScript;

    public Transform[] spawnLocations;
    public bool canHonk;
    public bool isTakingDamage;
    public bool isAttacking;

    // variables for moving, rotation, and moving to player speed
    public float moveSpeed;
    public float moveToPlayerSpeed;
    public float lookRotationSpeed;
    public float rotationSpeed;
    //transform that entity moves towards 
    public Transform Player;

    //transform that entity rotate towards 
    public Transform lookPlayer;
    public bool isWaiting;
    public bool isLookingAtPlayer;

    // all the transforms where the player will move towards
    public Transform locationOne;
    public Transform locationTwo;
    public Transform locationThree;
    public Transform despawnLocation;


    public bool isMoving;
    public bool moveToLocationOne;
    public bool moveToLocationTwo;
    public bool moveToLocationThree;
    public bool Despawning;

    [Header("Behaviors")]
    public bool isTriggered;
    public bool isFleeing;
    public GameManager gameManager;

    [Header("Sorting layer distances")]
    public float closeRingNum;
    public float midRingNum;
    public float farRingNum;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isMoving = true;
        moveToLocationOne = true;
        isLookingAtPlayer = false;

        int randomIndex = Random.Range(0, spawnLocations.Length);
        transform.position = spawnLocations[randomIndex].position;
    }

    void Update()
    {
        EntityMovement();
        lookingAtPlayer();
        runningAwayFromPlayer();
        DespawnLocation();
        Attacking();
        sortinLayer();
    }
   

    void OnEnable()
    {
        isTriggered = false; // this is here to prevent instant aggression 
        gameObject.layer = 6; // 6 is the evidence object layer
    }

    void EntityMovement()
    {
            // checks if the player is moving
            if (isMoving == true)
            {
                deerManAnim.SetBool("isWalking", true);
            deerManAnim.SetBool("isIdle", false);
                //checks if player is moving to the location one
                if (moveToLocationOne == true)
                {
                    //moving mechanics
                    transform.position = Vector3.MoveTowards(transform.position, locationOne.position, moveSpeed * Time.deltaTime);
                    if (Vector3.Distance(transform.position, locationOne.position) < 0.1f)
                    {
                        StartCoroutine(moveRoutine());
                        moveToLocationOne = false;
                        moveToLocationTwo = true;
                    }
                }

                if (moveToLocationTwo == true)
                {
                    transform.position = Vector3.MoveTowards(transform.position, locationTwo.position, moveSpeed * Time.deltaTime);
                    if (Vector3.Distance(transform.position, locationTwo.position) < 0.1f)
                    {
                        StartCoroutine(moveRoutine());
                        moveToLocationThree = true;
                        moveToLocationTwo = false;
                    }
                }

                if (moveToLocationThree == true)
                {
                    transform.position = Vector3.MoveTowards(transform.position, locationThree.position, moveSpeed * Time.deltaTime);
                    if (Vector3.Distance(transform.position, locationThree.position) < 0.1f)
                    {
                        StartCoroutine(moveRoutine());
                        moveToLocationThree = false;
                        moveToLocationOne = true;

                    }
                }
            }

            Vector3 lookDirection = lookPlayer.position - transform.position;

            // checks if the direction is not zero
            if (lookDirection != Vector3.zero)
            {
                // calculates the roatation of the entity and the player.
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(lookDirection), lookRotationSpeed * Time.deltaTime);
            }
    }



    // function for object rotating towards the player
    void lookingAtPlayer()
    {
        if (isTriggered) // - Chuck: if the player takes ANY photo while it's spawned in
        {
            isLookingAtPlayer = true;
            isMoving = false;
            canHonk = true;
            //gameObject.name = "DeerMan_Real_Attacking";
        }
        if (isLookingAtPlayer)
        {
            deerManAnim.speed = 3f;
            // creates a vector three and is equal to the player position
            Vector3 targetPosition = Player.position;

            // setting the targetposition to the entity Y position which is zero
            targetPosition.y = transform.position.y;

            // moves the entity towards the player
            transform.position = Vector3.MoveTowards(transform.position, Player.position, moveToPlayerSpeed * Time.deltaTime);
            if(Vector3.Distance(transform.position, Player.position) < 0.1f)
            {
                canHonk = false;
                isLookingAtPlayer = false;
                StartCoroutine(entityMoveAwayRoutine());
                return;
            }
        }
    }

    // despawn mechanics
    void DespawnLocation()
    {
        if(Despawning)
        {
            deerManAnim.speed = 3f;
            transform.position = Vector3.MoveTowards(transform.position, despawnLocation.position, moveToPlayerSpeed * Time.deltaTime);
            if(transform.position == despawnLocation.position)
            {
                gameObject.SetActive(false);
                gameManager.deerManSpawned = false;
            }
        }
    }

    void runningAwayFromPlayer()
    {
        if(canHonk)
        {
            if(carHornScript.isHonking)
            {
                isLookingAtPlayer = false;
                isTriggered = false;
                Despawning = true;
            }
        }
    }

    IEnumerator moveRoutine()
    {
        isMoving = false;
        deerManAnim.SetBool("isWalking", false);
        deerManAnim.SetBool("isIdle",  true);
        yield return new WaitForSeconds(5);
        isMoving = true;
    }

    IEnumerator entityMoveAwayRoutine()
    {
        isAttacking = true;
        isTriggered = false;
        canHonk = false;
        yield return new WaitForSeconds(5);
        gameManager.carDamage++;
        isAttacking = false;
        Despawning = true;
    }

    void Attacking()
    {
        if(isAttacking == true)
        {
            deerManAnim.speed = 1;
            deerManAnim.SetBool("isAttacking", true);
        }
        if(isAttacking == false)
        {
            deerManAnim.SetBool("isAttacking", false);
        }
    }

    void sortinLayer()
    {
        float distance = Vector3.Distance(transform.position, Player.position);
        Debug.Log(distance);

        if (distance >= midRingNum && distance <= farRingNum)
        {
            //Debug.Log("Far Ring");
            sortingLayerScript.SetSortingLayer(sortingLayerScript.farRing);
        }
        if(distance > closeRingNum && distance < midRingNum)
        {
            //Debug.Log("Mid Ring");
            sortingLayerScript.SetSortingLayer(sortingLayerScript.midRing);
        }
        if (distance <= closeRingNum)
        {
            //Debug.Log("Close Ring");
            sortingLayerScript.SetSortingLayer(sortingLayerScript.closeRing);
        }
    }

}
