using UnityEngine;

public class StageManager : MonoBehaviour
{
    [Header("それぞれの席のコライダー")]
    public BoxCollider2D seatC;
    public BoxCollider2D seatA;
    public BoxCollider2D seatT;

    [Header("クリア時に出現させるネコ")]
    public GameObject catObject; // ←★ ここにネコを入れる枠を作りました！

    [Header("判定の有効距離（どれだけ近づいたら吸い付くか）")]
    public float snapDistance = 0.8f;

    private GameObject charC;
    private GameObject charA;
    private GameObject charT;

    private bool isCleared = false;

    void Start()
    {
        // 画面内のC, A, Tのオブジェクトを名前で探して捕まえる
        charC = GameObject.Find("C");
        charA = GameObject.Find("A");
        charT = GameObject.Find("T");
    }

    void Update()
    {
        if (isCleared) return; // クリア済みの場合は何もしない

        // 3文字すべてが「正しい席」にスナップされたかチェック
        bool cCorrect = CheckAndSnap(charC, seatC);
        bool aCorrect = CheckAndSnap(charA, seatA);
        bool tCorrect = CheckAndSnap(charT, seatT);

        // すべて正解の位置にあればステージクリア！
        if (cCorrect && aCorrect && tCorrect)
        {
            isCleared = true;
            Debug.Log("✨✨ SUCCESS! C・A・T が完成しました！ ✨✨");

            // ▼▼▼ ここで隠していたネコを出現させる！ ▼▼▼
            if (catObject != null)
            {
                // SetActive(true) でチェックボックスをONにする
                catObject.SetActive(true);
                Debug.Log("🐈 ネコが出現しました！");
            }
            // ▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲
        }
    }

    /// <summary>
    /// 文字が席に近いか判定し、近ければ吸い付け（スナップ）て移動を止める関数
    /// </summary>
    private bool CheckAndSnap(GameObject character, BoxCollider2D seat)
    {
        if (character == null || seat == null) return false;

        RoamingCharacter roamingScript = character.GetComponent<RoamingCharacter>();

        if (roamingScript != null && roamingScript.IsDraggingProperty)
        {
            return false;
        }

        float distance = Vector2.Distance(character.transform.position, seat.transform.position);

        if (distance < snapDistance)
        {
            character.transform.position = new Vector3(seat.transform.position.x, seat.transform.position.y, character.transform.position.z);

            if (roamingScript != null && roamingScript.enabled)
            {
                roamingScript.enabled = false;
                character.transform.localRotation = Quaternion.identity;
            }
            return true;
        }

        return false;
    }
}