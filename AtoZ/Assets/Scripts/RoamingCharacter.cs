using UnityEngine;
using System.Collections;

public class RoamingCharacter : MonoBehaviour
{
    [Header("ベースとなる走るスピード")]
    public float baseMoveSpeed = 2.0f;
    [Header("動き回るエリアの横幅（中心からの距離）")]
    public float roamRangeX = 5.0f;

    [Header("つかんだ時の演出設定")]
    public float dragScaleMultiplier = 1.2f; // つかんだ時何倍の大きさにするか
    public float dragRotationAngle = 15f;    // つかんだ時どれくらい傾けるか

    private float currentMoveSpeed;
    private bool isResting = false;
    private int moveDirection = 1;

    private bool isDragging = false;
    private Vector3 offset;
    private Camera mainCamera;

    // 元のサイズと角度を記憶しておく変数
    private Vector3 originalScale;
    private Quaternion originalRotation;

    void Start()
    {
        mainCamera = Camera.main;
        currentMoveSpeed = baseMoveSpeed * Random.Range(0.7f, 1.3f);

        // 最初期状態のサイズと角度をしっかりキープしておく
        originalScale = transform.localScale;
        originalRotation = transform.localRotation;

        StartCoroutine(RestDecisionLoop());
    }

    void Update()
    {
        if (isDragging)
        {
            DragFollowMouse();
        }
        else if (!isResting)
        {
            RoamAround();
        }
    }

    private void RoamAround()
    {
        transform.Translate(Vector3.right * moveDirection * currentMoveSpeed * Time.deltaTime);

        if (transform.position.x > roamRangeX && moveDirection > 0)
        {
            ChangeDirection(-1);
        }
        else if (transform.position.x < -roamRangeX && moveDirection < 0)
        {
            ChangeDirection(1);
        }
    }

    private void ChangeDirection(int direction)
    {
        moveDirection = direction;

        // 向きを変える時は、記憶している元のスケールのX成分をいじる
        originalScale.x = Mathf.Abs(originalScale.x) * moveDirection;

        // ドラッグ中でなければ即座に反映
        if (!isDragging)
        {
            transform.localScale = originalScale;
        }
    }

    // --- つかんだ瞬間の処理 ---
    void OnMouseDown()
    {
        isDragging = true;

        Vector3 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        offset = transform.position - new Vector3(mousePos.x, mousePos.y, transform.position.z);

        // 【演出】ちょっと大きくして、すこし傾ける！
        transform.localScale = originalScale * dragScaleMultiplier;
        transform.localRotation = Quaternion.Euler(0, 0, dragRotationAngle * -moveDirection);

        Debug.Log(gameObject.name + " をつかんだ！");
    }

    private void DragFollowMouse()
    {
        Vector3 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector3 targetPos = new Vector3(mousePos.x, mousePos.y, transform.position.z) + offset;
        transform.position = targetPos;
    }

    // --- はなした瞬間の処理 ---
    void OnMouseUp()
    {
        isDragging = false;

        // 【演出】サイズと角度を元通りにお行儀よく戻す！
        transform.localScale = originalScale;
        transform.localRotation = originalRotation;

        Debug.Log(gameObject.name + " をはなした。");
    }

    private IEnumerator RestDecisionLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(3f, 6f);
            yield return new WaitForSeconds(waitTime);

            if (isDragging) continue;

            if (isResting)
            {
                isResting = false;
            }
            else
            {
                if (Random.value > 0.5f)
                {
                    isResting = true;
                }
            }
        }
    }

    // 外部からドラッグ中かどうかを安全に読み取るための窓口（プロパティ）
    public bool IsDraggingProperty => isDragging;
}