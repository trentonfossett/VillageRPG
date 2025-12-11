//using Mono.Cecil.Cil;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class ConrolNPCGuard : MonoBehaviour
{
    bool playerActivated;
    [SerializeField] 
    bool canHearPlayer;
    public enum GUARD_TYPE { IDLE = 0, PATROLLER = 1, CHASER = 2 };

    [SerializeField]
    public GUARD_TYPE guardType;
    public GameObject player;



    public List<GameObject> wayPoints = new List<GameObject>(); 
    int wayPointIndex = 0;
    [HideInInspector] 
    public Animator anim;
    AnimatorStateInfo info;

    void Start()
    {
        anim = GetComponent<Animator>();
        if (guardType == GUARD_TYPE.IDLE) 
            anim.SetBool("isIdleGuard", true);
        else if (guardType == GUARD_TYPE.PATROLLER) 
            anim.SetBool("isPatrolGuard", true); 
        else if (guardType == GUARD_TYPE.CHASER) 
            anim.SetBool("isChaserGuard", true);
    }

    
    void Update()
    {
        if (info.IsName("Chase"))
        {
            GetComponent<NavMeshAgent>().speed = 2.5f;
            GetComponent<NavMeshAgent>().isStopped = false;
            GetComponent<NavMeshAgent>().SetDestination(player.transform.position);
        }
        else if (info.IsName("Attack"))
        {
            transform.LookAt(new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z));
            GetComponent<NavMeshAgent>().isStopped = true;

            if (info.normalizedTime % 1.0 >= .98 && isVeryNearPlayer()) {
                player.GetComponent<ControlPlayer>().DecreaseHealth(10);
            }
        }

        info = anim.GetCurrentAnimatorStateInfo(0);
        if (info.IsName("Idle") || info.IsName("Patrol"))
        {
            if (isNearPlayer() && canHearPlayer) SetGuardType(GUARD_TYPE.CHASER);
        }

            if (isNearPlayer())
            anim.SetBool("isWithinAttackingRange", true);
        else 
            anim.SetBool("isWithinAttackingRange", false);

        if (info.IsName("Patrol")) {
            GetComponent<NavMeshAgent>().isStopped = false; 
            if (Vector3.Distance(transform.position, wayPoints[wayPointIndex].transform.position) < 1.5f) 
                wayPointIndex++;
                
            if (wayPointIndex > wayPoints.Count + 1) 
                wayPointIndex = 0; 
                GetComponent<NavMeshAgent>().SetDestination(wayPoints[wayPointIndex].transform.position);
        }
        if (!playerActivated) { 
            player = GameObject.Find("Player"); 
            playerActivated = true;
        }

        //if (info.IsName("Idle")) { 
          //  if (isNearPlayer())
                //SetGuardType(GUARD_TYPE.CHASER);
        //}
    }
    bool isNearPlayer()
    {
        if (Vector3.Distance(transform.position, player.transform.position) < 2.0f)
            return true;
        else return false;
    }

    public void Dies() {
        
        anim.SetTrigger("isDying");
    }

    bool isVeryNearPlayer()
    {
        if (Vector3.Distance(transform.position, player.transform.position) < 1.5f)
            return true; 
        else return false;
    
   
    }

    public void SetGuardType(GUARD_TYPE newType)
    {
        guardType = newType;
        anim.SetBool("isIdleGuard", false); 
        anim.SetBool("isPatrolGuard", false);
        anim.SetBool("isChaserGuard", false); 
        
        switch (guardType)
        {
            case GUARD_TYPE.IDLE: anim.SetBool("isIdleGuard", true);
                break;
            case GUARD_TYPE.PATROLLER: anim.SetBool("isPatrolGuard", true); 
                break;
            case GUARD_TYPE.CHASER: anim.SetBool("isChaserGuard", true);
                break;
            default: anim.SetBool("isIdleGuard", true);
                break;
        }
    }
}
