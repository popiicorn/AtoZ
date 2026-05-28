using UnityEngine;
using System.Collections;

public class RoamingCharacter : MonoBehaviour
{
    [Header("ベースとなる走るスピード")]
    public float baseMoveSpeed = 2.0f;

    [Header("動き回るエリアの設定")]
    public Vector2 roamCenter = Vector2.zero; // ★追加：制限エリアの中心位置（X, Y）
    public float roamRangeX = 5.0f; // 中心から左右にどこまで行けるか
    public float roamRangeY = 3.0f; // 中心から上下にどこまで行けるか

    [Header("つかんだ時の演出設定")]
    public float dragScaleMultiplier = 1.2f;
    public float dragRotationAngle = 15f;

    private float currentMoveSpeed;
    private bool isResting = false;

    private Vector2 moveDirection2D;

    private bool isDragging = false;
    private Vector3 offset;
    private Camera mainCamera;

    private Vector3 originalScale;
    private Quaternion originalRotation;

    void Start()
    {
        mainCamera = Camera.main;
        currentMoveSpeed = baseMoveSpeed * Random.Range(0.7f, 1.3f);

        originalScale = transform.localScale;
        originalRotation = transform.localRotation;

        PickRandomDirection();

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
        transform.Translate(moveDirection2D * currentMoveSpeed * Time.deltaTime);

        bool bounced = false;

        // 中心位置からのズレを計算
        float deltaX = transform.position.x - roamCenter.x;
        float deltaY = transform.position.y - roamCenter.y;

        // ★横の壁（X軸）にぶつかったら跳ね返る
        if (Mathf.Abs(deltaX) > roamRangeX)
        {
            moveDirection2D.x *= -1;
            transform.position = new Vector3(roamCenter.x + Mathf.Sign(deltaX) * roamRangeX, transform.position.y, transform.position.z);
            bounced = true;
        }
        // ★縦の壁（Y軸）にぶつかったら跳ね返る
        if (Mathf.Abs(deltaY) > roamRangeY)
        {
            moveDirection2D.y *= -1;
            transform.position = new Vector3(transform.position.x, roamCenter.y + Mathf.Sign(deltaY) * roamRangeY, transform.position.z);
            bounced = true;
        }

        if (bounced)
        {
            UpdateFacingDirection();
        }
    }

    private void PickRandomDirection()
    {
        float randomAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        moveDirection2D = new Vector2(Mathf.Cos(randomAngle), Mathf.Sin(randomAngle)).normalized;
        UpdateFacingDirection();
    }

    private void UpdateFacingDirection()
    {
        float facingX = moveDirection2D.x >= 0 ? 1f : -1f;
        originalScale.x = Mathf.Abs(originalScale.x) * facingX;

        if (!isDragging)
        {
            transform.localScale = originalScale;
        }
    }

    void OnMouseDown()
    {
        isDragging = true;

        Vector3 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        offset = transform.position - new Vector3(mousePos.x, mousePos.y, transform.position.z);

        float facingX = moveDirection2D.x >= 0 ? 1f : -1f;
        transform.localScale = originalScale * dragScaleMultiplier;
        transform.localRotation = Quaternion.Euler(0, 0, dragRotationAngle * -facingX);

        Debug.Log(gameObject.name + " をつかんだ！");
    }

    private void DragFollowMouse()
    {
        Vector3 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector3 targetPos = new Vector3(mousePos.x, mousePos.y, transform.position.z) + offset;
        transform.position = targetPos;
    }

    void OnMouseUp()
    {
        isDragging = false;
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
                PickRandomDirection();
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

    public bool IsDraggingProperty => isDragging;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDragging || !enabled) return;

        if (collision.gameObject.GetComponent<RoamingCharacter>() != null)
        {
            moveDirection2D *= -1;
            UpdateFacingDirection();
            isResting = false;
        }
    }

    // ========================================================
    // ★ 追加：シーンビューで行動範囲を視覚的に確認する機能
    // ========================================================
    private void OnDrawGizmosSelected()
    {
        // 線の色を分かりやすい緑色に設定（半透明なども可能）
        Gizmos.color = Color.green;

        // 中心位置（X, Y）を設定
        Vector3 center = new Vector3(roamCenter.x, roamCenter.y, 0f);

        // roamRangeは「中心からの距離（半径）」なので、実際の枠のサイズ（直径）は2倍にする
        Vector3 size = new Vector3(roamRangeX * 2f, roamRangeY * 2f, 0f);

        // シーンビューにだけ四角い枠線を描画する
        Gizmos.DrawWireCube(center, size);
    }
}