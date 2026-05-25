using TMPro;
using UnityEngine;

public class DamageNumberWorldView : MonoBehaviour
{
    [SerializeField] private TMP_Text text;

    [Header("Visual")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color criticalColor = Color.yellow;

    [Header("Animation")]
    [SerializeField] private float lifetime = 0.9f;
    [SerializeField] private float moveUpSpeed = 1.2f;
    [SerializeField] private float fadeStartTime = 0.3f;

    private Camera _targetCamera;
    private float _timer;
    private Color _startColor;

    private void Awake()
    {
        if (text == null)
            text = GetComponentInChildren<TMP_Text>();
    }

    public void Init(float damage, bool isCritical, Camera targetCamera)
    {
        _targetCamera = targetCamera;
        _timer = 0f;

        if (text == null)
            return;

        text.text = Mathf.RoundToInt(damage).ToString();
        text.color = isCritical ? criticalColor : normalColor;
        _startColor = text.color;
    }

    private void Update()
    {
        _timer += Time.deltaTime;

        transform.position += Vector3.up * (moveUpSpeed * Time.deltaTime);

        FaceCamera();

        if (text != null)
        {
            float fadeT = Mathf.InverseLerp(fadeStartTime, lifetime, _timer);

            Color color = _startColor;
            color.a = 1f - fadeT;
            text.color = color;
        }

        if (_timer >= lifetime)
            Destroy(gameObject);
    }

    private void FaceCamera()
    {
        if (_targetCamera == null)
        {
            _targetCamera = Camera.main;

            if (_targetCamera == null)
                return;
        }

        Vector3 directionToCamera = transform.position - _targetCamera.transform.position;

        if (directionToCamera.sqrMagnitude < 0.001f)
            return;

        transform.rotation = Quaternion.LookRotation(directionToCamera);
    }
}