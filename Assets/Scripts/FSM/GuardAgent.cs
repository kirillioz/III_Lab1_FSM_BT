using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class GuardAgent : MonoBehaviour
{
    [SerializeField] private NavMeshAgent _agent;
    [SerializeField] private Transform[] _wayPoints;
    [SerializeField] private Transform _player;
    [SerializeField] private StateMachine _machine;
    [SerializeField] private float _speedPatrol = 3f;
    [SerializeField] private float _speedChase = 5f;
    [SerializeField] private float _attackDistance = 1.5f;

    [Header("Глаза бота")]
    [SerializeField] private float _viewDistance = 10f;
    [SerializeField] private float _viewAngle = 90f;
    // Препятствие перед ботом: стена, игрок?
    [SerializeField] private LayerMask _obstacleMask;

    private Node _rootNode;


    public Vector3 LastKnownPosition {  get; set; }

    // =>, означает что перменные можно читать, но изменять извне нельзя!
    public NavMeshAgent Agent => _agent;
    public Transform[] WayPoints => _wayPoints;
    public float SpeedPatrol => _speedPatrol;
    public StateMachine Machine => _machine;
    public Transform Player => _player;
    public float SpeedChase => _speedChase;
    public float AttackDistance => _attackDistance;

    private void Start()
    {
        //_machine = GetComponent<StateMachine>(); FSM
        _agent = GetComponent<NavMeshAgent>(); // FSM, BT
        //_machine.ChangeState(new PatrolState(this)); FSM

        _rootNode = new Selector(new List<Node>
        {
            new AttackNode(this),

            new Sequence(new List<Node>
            {
                new AlertNode(this),
                new ChaseNode(this)
            }),

            new SearchNode(this),

            new PatrolNode(this)
        });
    }

    private void Update()
    {
        _rootNode?.Tick();
    }

    public bool CanSeePlayer()
    {
        if (_player == null) return false;

        if (Vector3.Distance(transform.position, _player.position) > _viewDistance) return false;

        Vector3 directionToPlayer = (_player.position - transform.position).normalized;
        float angleBetween = Vector3.Angle(transform.forward, directionToPlayer);

        if (angleBetween > _viewAngle / 2) return false;

        Vector3 startPoint = transform.position + Vector3.up * 0.2f + transform.forward * 0.6f;
        Vector3 targetPoint = _player.position + Vector3.up;
        Vector3 direction = (targetPoint - startPoint).normalized;
        RaycastHit hit;

        Debug.DrawRay(startPoint, direction, Color.green);
        if (Physics.Raycast(startPoint, direction, out hit, _viewDistance))
        {

            Debug.Log("Луч видит: " + hit.collider.gameObject.name);

            if (hit.collider.CompareTag("Player"))
            {
                return true;
            }
        }
        return false;
    }
}
    
