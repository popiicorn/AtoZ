using UnityEngine;

public class StageManager : MonoBehaviour
{
    [Header("それぞれの席のコライダー")]
    public BoxCollider2D seatC;
    public BoxCollider2D seatA;
    public BoxCollider2D seatT;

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
        }
    }

    /// <summary>
    /// 文字が席に近いか判定し、近ければ吸い付け（スナップ）て移動を止める関数
    /// </summary>
    private bool CheckAndSnap(GameObject character, BoxCollider2D seat)
    {
        if (character == null || seat == null) return false;

        // キャラクターのスクリプトを取得
        RoamingCharacter roamingScript = character.GetComponent<RoamingCharacter>();

        // 【重要】プレイヤーが今まさにドラッグ中の場合は、吸い付け判定をスキップする
        // （※以前上書きしたRoamingCharacterに「isDragging」という変数があるため、それを外部から参照できるように後述の修正をします）
        if (roamingScript != null && roamingScript.IsDraggingProperty)
        {
            return false;
        }

        // 席と文字の現在の距離を計算
        float distance = Vector2.Distance(character.transform.position, seat.transform.position);

        // もし設定された距離より近ければ、カチッと吸い付ける
        if (distance < snapDistance)
        {
            // 位置を席のぴったり真ん中に固定
            character.transform.position = new Vector3(seat.transform.position.x, seat.transform.position.y, character.transform.position.z);

            // トコトコ歩くスクリプトをOFFにして、その場に大人しくさせる
            if (roamingScript != null && roamingScript.enabled)
            {
                roamingScript.enabled = false;
                // 角度とサイズをお行儀よく戻す
                character.transform.localRotation = Quaternion.identity;
                Debug.Log($"{character.name} が席にセットされました！");
            }
            return true; // 正解！
        }

        return false;
    }
}