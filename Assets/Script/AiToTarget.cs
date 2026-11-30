using UnityEngine;
using UnityEngine.AI;
public class AiToTarget : MonoBehaviour
{
    [SerializeField] private Transform[] _targets;
    private NavMeshAgent _meshAgent;
    private int _currentIndex;

    private void Awake()
    {
        _meshAgent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        if (_targets.Length > 0)
        {
            _meshAgent.SetDestination(_targets[0].position);
        }
    }

    private void Update()
    {
        if (_targets.Length == 0 || _meshAgent.pathPending) return;

        if (_meshAgent.remainingDistance <= 0.3f)
        {
            _currentIndex = (_currentIndex + 1) % _targets.Length;
            _meshAgent.SetDestination(_targets[_currentIndex].position);
        }
    }
}