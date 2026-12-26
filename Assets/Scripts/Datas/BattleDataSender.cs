using UnityEngine;

public static class BattleDataSender
{
    // ホーム画面で選択された敵の SlimeForm
    public static SlimeForm SelectedEnemyForm { get; set; }

    // ホーム画面で選択された敵のレベル（デフォルト 1）
    public static int SelectedEnemyLevel { get; set; } = 1;

    // プレイヤーが選択したスライムフォーム
    public static SlimeForm SelectedSlimeForm;
}