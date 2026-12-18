using UnityEngine;
using System.Collections;

public class Bus : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;
    public float targetZ = 2899f;

    public bool IsMoving { get; private set; }

    public float exitStops = 2555f;
    public bool HasReachedExitStop { get; private set; }

    private Coroutine movementCoroutine;

    public void SpawnBus()
    {
        gameObject.SetActive(true);
        MoveToZ(targetZ);
    }

    public void MoveToZ(float destinationZ)
    {
        if (movementCoroutine != null)
            StopCoroutine(movementCoroutine);

        HasReachedExitStop = false;
        movementCoroutine = StartCoroutine(MoveBus(destinationZ));
    }

    IEnumerator MoveBus(float destinationZ)
    {
        IsMoving = true;

        while (Mathf.Abs(transform.position.z - destinationZ) > 0.05f)
        {
            Vector3 targetPosition = new Vector3(
                transform.position.x,
                transform.position.y,
                destinationZ
            );

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = new Vector3(
            transform.position.x,
            transform.position.y,
            destinationZ
        );

        IsMoving = false;
        HasReachedExitStop = Mathf.Abs(destinationZ - exitStops) < 0.05f;
        movementCoroutine = null;
    }
}

