using System.Collections;
using UnityEngine;

public class GamblerIdle : MonoBehaviour
{
    [SerializeField] private float idleBobHeight = 0.03f;
    [SerializeField] private float idleBobSpeed = 2.5f;

    [SerializeField] private Vector2 flipInterval = new Vector2(4f, 10f);


    private SpriteRenderer sr;
    private Vector3 basePos;
    private float phaseOffset;
    private float currentHopY;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        basePos = transform.localPosition;
        // Random starting offset
        phaseOffset = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Start()
    {
            StartCoroutine(flipping());
    }

    private void Update()
    {
        float idleY = Mathf.Sin(Time.time * idleBobSpeed + phaseOffset) * idleBobHeight;
        transform.localPosition = basePos + Vector3.up * (idleY + currentHopY);
    }

    private IEnumerator flipping()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(flipInterval.x, flipInterval.y));

                       // left/right glance
            if (sr != null && Random.value > 0.5f)
                sr.flipX = !sr.flipX;
        }
    }
}