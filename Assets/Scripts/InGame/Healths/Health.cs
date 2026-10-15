using UnityEngine;
using UnityEngine.UI;
public class Health : MonoBehaviour
{
    //体力設定
    [Header("Maximum_Health")]
    public int maxHP = 100;

    // HPゲージ
    [Header("HPgauge")]
    [SerializeField]
    private Image hpBar;

    protected Wallet wallet;

    protected DeckManager deckManager;

    //現在体力
    public int currentHP;

    private void Awake()
    {
        // 最大HPを現在HPに設定
        currentHP = maxHP;

        // HPゲージを更新
        UpdateHPBar();

        if(wallet == null)
        {
            wallet = FindFirstObjectByType<Wallet>();
        }
        if(deckManager == null)
        {
            deckManager = FindFirstObjectByType<DeckManager>();
        }
    }

    protected virtual void Update()
    {

    }


    /// <summary>
    /// 攻撃を与えるスクリプトから呼び出されダメージを受ける
    /// </summary>
    public virtual void Damage(int damage)
    {
        // ダメージ分HPを減らす
        currentHP -= damage;

        // currentHPと0を比べて、大きい方を返すので体力が0未満にならない
        currentHP = Mathf.Max(currentHP, 0);

        // HPゲージを更新
        UpdateHPBar();

        //文字列補間...文字列の中に変数や式を直接埋め込み、実行時にその部分を実際の値に置き換えて1つの文字列にする仕組み
        Debug.Log($"{name} HP : {currentHP}");

        //体力が０の場合、敵はマネーを渡して、消去する
        if (currentHP <= 0)
        {

            if (gameObject.CompareTag("Enemy"))
            {
                MoneyDrop();
            }
            DestroyMob();
        }
    }

    /// <summary>
    /// 体力を回復する処理です
    /// </summary>
    public void Heal(int power)
    {
        currentHP += power;              // health 内の変数 currentHP(現在体力) に healPower を足す(回復する)
        if (currentHP > maxHP)         // もし maxHP(最大体力) を越した場合は maxHP と同じ体力にします
        {
            currentHP = maxHP;
            Debug.Log("最大HPを越しての回復になりました");
        }
        UpdateHPBar();
        Debug.Log($"[HealEffect]{name} HP : {currentHP}");

    }

    /// <summary>
    /// HPゲージを更新する
    /// </summary>
    public void UpdateHPBar()
    {
        // HPバーが設定されていなければ何もしない
        if (hpBar == null)
            return;

        // 最大HPが0以下なら何もしない
        if (maxHP <= 0)
            return;

        // HPの割合を計算
        float hpRate = (float)currentHP / maxHP;

        // HPゲージに割合を設定
        hpBar.fillAmount = hpRate;
    }

    public void DestroyMob()
    {
        Destroy(gameObject);
    }
    protected virtual void MoneyDrop()
    {

    }
}
