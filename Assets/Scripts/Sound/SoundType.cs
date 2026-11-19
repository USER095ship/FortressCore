// サウンド種別

/// <summary>
/// 音量の種類。AudioMixerの公開パラメータ名と対応する
/// </summary>
public enum VolumeType
{
    Master,
    BGM,
    BattleSE,
    SystemSE
}

/// <summary>
/// SEの種類。再生するAudioSource(=Mixerグループ)を切り替える
/// </summary>
public enum SEType
{
    System,
    Battle
}

