using UnityEngine;

public class CaneCollisionDetector : MonoBehaviour
{
    // 可以手動指定玩家(或XR Origin)，這樣就不會抓錯root
    public Transform player;

    void Start()
    {
        // 如果沒手動拖，就先抓最上層
        if (player == null)
            player = transform.root;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Obstacle")) return;

        // 撞擊點的世界方向：從玩家看出去到撞擊點
        Vector3 hitWorldDir = collision.contacts[0].point - player.position;

        // 不看高度，只看平面
        hitWorldDir.y = 0f;
        hitWorldDir.Normalize();

        // 轉到玩家自己的座標系
        Vector3 localDir = player.InverseTransformDirection(hitWorldDir);

        string dir = GetCollisionDirection(localDir);
        Debug.Log($"碰到障礙物：{collision.gameObject.name} 方向：{dir}");
    }

    string GetCollisionDirection(Vector3 localDir)
    {
        // 取絕對值，看哪個軸向比較「占優勢」
        float absX = Mathf.Abs(localDir.x);
        float absZ = Mathf.Abs(localDir.z);

        // 左右 vs 前後，誰比較大就算誰
        if (absX > absZ)
        {
            // 左右
            return localDir.x > 0 ? "右方 (Right)" : "左方 (Left)";
        }
        else
        {
            // 前後
            return localDir.z > 0 ? "前方 (Front)" : "後方 (Back)";
        }
    }
}
