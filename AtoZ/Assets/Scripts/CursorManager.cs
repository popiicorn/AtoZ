using UnityEngine;

public class CursorManager : MonoBehaviour
{
    [SerializeField] private Texture2D icon; // インスペクターから設定する指の画像
    [SerializeField] private Vector2 hotSpot = Vector2.zero; // 指の先端の位置（左上なら 0, 0 付近）

    private int size; // 計算されたカーソルサイズ

    private void Awake()
    {
        // 1920基準の計算のあとに、後ろに「* 2f」などをつけて倍率を上げます
        size = Mathf.RoundToInt(((57f * Screen.width) / 1920f) * 1.5f); // n倍の大きさに！

        // 最大サイズの上限を一応ケア（Unityのカーソル上限は大体128〜256ピクセルです）
        if (size > 256) size = 256;
        if (size < 32) size = 32;
    }

    private void Start()
    {
        // ゲーム開始時にカスタムカーソルを適用
        SetCursor(icon);
    }

    /// <summary>
    /// マウスカーソルの画像を設定します。
    /// </summary>
    public void SetCursor(Texture2D cursorTexture)
    {
        // 引数がnullならデフォルトのiconを使用
        if (cursorTexture == null)
        {
            cursorTexture = this.icon;
        }

        // それでもnull（画像が未設定）ならシステムデフォルトに戻す
        if (cursorTexture == null)
        {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            Debug.LogWarning("CursorManager: 画像が設定されていないためデフォルトに戻しました。");
            return;
        }

        // 安全にリサイズしたテクスチャを生成
        Texture2D resizedIcon = ResizeTexture(cursorTexture, size, size);

        if (resizedIcon != null)
        {
            // カーソルを変更。ForceSoftwareにすることで、リサイズしたテクスチャが確実に適用されます。
            Cursor.SetCursor(resizedIcon, hotSpot, CursorMode.ForceSoftware);
            Debug.Log($"CursorManager: カーソルを変更しました。サイズ: {size}x{size}");
        }
    }

    /// <summary>
    /// Texture2Dを安全にリサイズする関数（RenderTextureを使用）
    /// </summary>
    private Texture2D ResizeTexture(Texture2D srcTexture, int newWidth, int newHeight)
    {
        if (srcTexture == null) return null;

        // 一時的なレンダーテクスチャを作成して、そこに元の画像をきれいに描画（コピー）する
        RenderTexture rt = RenderTexture.GetTemporary(newWidth, newHeight);
        RenderTexture.active = rt;

        // 画質を保つための設定
        srcTexture.filterMode = FilterMode.Bilinear;
        Graphics.Blit(srcTexture, rt);

        // リサイズ後のデータを入れる新しいTexture2Dを作成
        Texture2D result = new Texture2D(newWidth, newHeight, TextureFormat.RGBA32, false);
        result.ReadPixels(new Rect(0, 0, newWidth, newHeight), 0, 0);
        result.Apply();

        // 後片付け（メモリリーク防止）
        RenderTexture.active = null;
        RenderTexture.ReleaseTemporary(rt);

        return result;
    }
}