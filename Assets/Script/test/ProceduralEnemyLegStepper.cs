using System.Collections;
using UnityEngine;

public class ProceduralEnemyLegStepper : MonoBehaviour
{
    [Header("Targets")]
    [SerializeField] private Transform leftFootTarget;
    [SerializeField] private Transform rightFootTarget;

    [Header("Body")]
    [SerializeField] private Transform enemyRoot;

    [Header("Step Settings")]
    [SerializeField] private float stepDistance = 0.18f;
    [SerializeField] private float stepLength = 0.18f;
    [SerializeField] private float stepHeight = 0.08f;
    [SerializeField] private float stepSpeed = 20f;

    [Header("Movement")]
    [SerializeField] private float minMoveDistance = 0.0001f;

    private Vector3 _lastRootPosition;
    private Vector3 _moveDirection;

    private Vector3 _leftLocalHome;
    private Vector3 _rightLocalHome;

    private bool _isStepping;
    private bool _leftTurn = true;

    private void Start()
    {
        if (enemyRoot == null)
            enemyRoot = transform;

        _lastRootPosition = enemyRoot.position;

        // ÑHÑpÑÅÑÄÑ}ÑyÑ~ÑpÑuÑ} ÑÉÑÑÑpÑ~ÑtÑpÑÇÑÑÑ~ÑçÑu ÑÅÑÄÑxÑyÑàÑyÑy Ñ~ÑÄÑs ÑÄÑÑÑ~ÑÄÑÉÑyÑÑÑuÑ|ÑéÑ~ÑÄ ÑrÑÇÑpÑsÑp.
        _leftLocalHome = enemyRoot.InverseTransformPoint(leftFootTarget.position);
        _rightLocalHome = enemyRoot.InverseTransformPoint(rightFootTarget.position);
    }

    private void LateUpdate()
    {
        Vector3 currentRootPosition = enemyRoot.position;
        Vector3 rootDelta = currentRootPosition - _lastRootPosition;
        _lastRootPosition = currentRootPosition;

        rootDelta.y = 0f;

        if (rootDelta.sqrMagnitude <= minMoveDistance)
            return;

        _moveDirection = rootDelta.normalized;

        // ÑBÑ@ÑGÑNÑO:
        // target ÑÄÑÉÑÑÑpÑvÑÑÑÉÑë ÑrÑ~ÑÖÑÑÑÇÑy Rig, Ñ~ÑÄ Ñ}Ñç Ñ{ÑÄÑ}ÑÅÑuÑ~ÑÉÑyÑÇÑÖÑuÑ} ÑtÑrÑyÑwÑuÑ~ÑyÑu ÑrÑÇÑpÑsÑp.
        // ÑPÑÄÑèÑÑÑÄÑ}ÑÖ Ñr Ñ}ÑyÑÇÑu Ñ~ÑÄÑsÑp Ñ{ÑpÑ{ ÑqÑÖÑtÑÑÑÄ ÑÄÑÉÑÑÑpÑvÑÑÑÉÑë Ñ~Ñp Ñ}ÑuÑÉÑÑÑu.
        if (!_isStepping)
        {
            leftFootTarget.position -= rootDelta;
            rightFootTarget.position -= rootDelta;
        }

        Vector3 leftHomeWorld = enemyRoot.TransformPoint(_leftLocalHome);
        Vector3 rightHomeWorld = enemyRoot.TransformPoint(_rightLocalHome);

        Vector3 leftDesired = leftHomeWorld + _moveDirection * stepLength;
        Vector3 rightDesired = rightHomeWorld + _moveDirection * stepLength;

        leftDesired.y = leftHomeWorld.y;
        rightDesired.y = rightHomeWorld.y;

        float leftDistance = Vector3.Distance(leftFootTarget.position, leftHomeWorld);
        float rightDistance = Vector3.Distance(rightFootTarget.position, rightHomeWorld);

        if (_isStepping)
            return;

        if (_leftTurn && leftDistance > stepDistance)
        {
            StartCoroutine(Step(leftFootTarget, leftDesired));
            _leftTurn = false;
        }
        else if (!_leftTurn && rightDistance > stepDistance)
        {
            StartCoroutine(Step(rightFootTarget, rightDesired));
            _leftTurn = true;
        }
    }

    private IEnumerator Step(Transform footTarget, Vector3 targetPosition)
    {
        _isStepping = true;

        Vector3 startPosition = footTarget.position;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * stepSpeed;

            Vector3 position = Vector3.Lerp(startPosition, targetPosition, t);
            position.y += Mathf.Sin(t * Mathf.PI) * stepHeight;

            footTarget.position = position;

            yield return null;
        }

        footTarget.position = targetPosition;

        _isStepping = false;
    }
}