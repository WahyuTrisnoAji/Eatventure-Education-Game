using UnityEngine;
using System.Collections;

public class MikoMovement : MonoBehaviour
{
    [Header("Kecepatan Lari")]
    [SerializeField] private float _moveSpeed = 1000f;
    
    private Animator _anim;
    private RectTransform _rectTransform;
    private Vector2 _startPosition;

    private void Awake()
    {
        _anim = GetComponent<Animator>();
        _rectTransform = GetComponent<RectTransform>();
    }

    private void Start()
    {
        _startPosition = _rectTransform.anchoredPosition;
    }

    public void WalkToTarget(RectTransform targetBtn, System.Action onArrived)
    {
        StartCoroutine(WalkRoutine(targetBtn, onArrived));
    }

    private IEnumerator WalkRoutine(RectTransform targetBtn, System.Action onArrived)
    {
        // 1. Tentukan Tujuan
        Vector2 targetPos = targetBtn.anchoredPosition;
        float offset = (targetPos.x < 0) ? 150f : -150f;
        targetPos.x += offset;

        // 2. Balik Badan (Flip)
        if (targetPos.x < _rectTransform.anchoredPosition.x)
            transform.localScale = new Vector3(-1, 1, 1);
        else
            transform.localScale = new Vector3(1, 1, 1);
        // 3. Mulai Animasi Lari
        _anim.SetBool("IsRunning", true);

        // 4. Proses Jalan (Looping sampe deket)
        while (Vector2.Distance(_rectTransform.anchoredPosition, targetPos) > 10f)
        {
            _rectTransform.anchoredPosition = Vector2.MoveTowards(
                _rectTransform.anchoredPosition, 
                targetPos, 
                _moveSpeed * Time.deltaTime
            );
            yield return null;
        }

        // 5. Sampai Tujuan
        _anim.SetBool("IsRunning", false);
        onArrived?.Invoke();
    }

    public void ResetPosition()
    {
        _rectTransform.anchoredPosition = _startPosition;
        transform.localScale = Vector3.one;
        _anim.SetBool("IsRunning", false);
    }
}