using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System.Collections.Generic;

/// <summary>
/// 夜の間だけ、範囲制限付きでカメラの移動とズームを行う
/// </summary>
public class NightCameraController : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;

    [Header("移動(基準位置からの範囲、カメラの向きが基準)")]
    [SerializeField] private float moveSpeed = 15f;
    [Tooltip("奥(カメラが向いている方向)へ動ける量")]
    [SerializeField] private float panForward = 25f;
    [Tooltip("手前(カメラ側)へ動ける量")]
    [SerializeField] private float panBack = 5f;
    [Tooltip("左へ動ける量")]
    [SerializeField] private float panLeft = 8f;
    [Tooltip("右へ動ける量")]
    [SerializeField] private float panRight = 8f;

    [Header("首振り(左右)")]
    [Tooltip("左右に振れる最大角度")]
    [SerializeField] private float maxYaw = 15f;
    [Tooltip("QEキーを押している間に振れる速さ(度/秒)")]
    [SerializeField] private float keyRotateSpeed = 30f;
    [Tooltip("ドラッグでの回転量(マウス1ピクセルあたりの度数)")]
    [SerializeField] private float dragSensitivity = 0.15f;
    [Tooltip("ONなら、右へドラッグすると右を向く。OFFなら逆向き")]
    [SerializeField] private bool dragFollowsMouse = true;

    [Header("首振り(上下)")]
    [Tooltip("基準の向きから、下へ向けられる最大角度")]
    [SerializeField] private float maxPitchDown = 15f;
    [Tooltip("基準の向きから、上へ向けられる最大角度")]
    [SerializeField] private float maxPitchUp = 0f;
    [Tooltip("ドラッグでの上下の回転量")]
    [SerializeField] private float pitchSensitivity = 0.1f;


    [Header("ズーム")]
    [Tooltip("ホイール1目盛りで動く量")]
    [SerializeField] private float zoomStep = 3f;
    [Tooltip("基準位置から近づける最大量")]
    [SerializeField] private float zoomInMax = 4f;
    [Tooltip("基準位置から離れられる最大量")]
    [SerializeField] private float zoomOutMax = 12f;
    [Tooltip("ONなら、カードの上にマウスがあるときと、マウスの左クリックをしている間はズームしない")]
    [SerializeField] private bool blockZoomOverCards = true;

    [Header("なめらかさ")]
    [Tooltip("大きいほど素早く追従する。0なら補間なし")]
    [SerializeField] private float smoothing = 12f;

    private bool active;
    private bool isDragRotating;
    private Vector3 basePosition;
    private Quaternion baseLocalRotation;
    private Vector3 baseEuler;
    private Quaternion flatRotation;
    private Vector2 panTarget, panCurrent;
    private float zoomTarget, zoomCurrent;
    private float yawTarget, yawCurrent;
    private float pitchTarget, pitchCurrent;

    private readonly List<RaycastResult> uiHits = new List<RaycastResult>();

    /// <summary>
    /// 夜の開始時に呼んでください。基準位置に戻し、操作を有効にします
    /// </summary>
    public void Begin(Vector3 nightBasePosition)
    {
        basePosition = nightBasePosition;
        baseLocalRotation = cameraTransform.localRotation;

        Vector3 e = baseLocalRotation.eulerAngles;
        baseEuler = new Vector3(Mathf.DeltaAngle(0f, e.x), Mathf.DeltaAngle(0f, e.y), 0f);
        flatRotation = Quaternion.Euler(0f, baseEuler.y, 0f);

        panTarget = panCurrent = Vector2.zero;
        zoomTarget = zoomCurrent = 0f;
        yawTarget = yawCurrent = 0f;
        pitchTarget = pitchCurrent = 0f;
        isDragRotating = false;
        active = true;
    }

    /// <summary>
    /// 昼の開始時に呼んでください。操作を無効にします
    /// </summary>
    public void End()
    {
        if (active && cameraTransform != null)
        {
            cameraTransform.localRotation = baseLocalRotation;
        }
        isDragRotating = false;
        active = false;
    }

    private void LateUpdate()
    {
        if (!active || cameraTransform == null)
        {
            return;
        }

        Mouse mouse = Mouse.current;
        if(isDragRotating && (mouse == null || !mouse.leftButton.isPressed))
        {
            isDragRotating = false;
        }

        // ゲーム終了後は、GameEndDirector がカメラを動かすので触らない
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            return;
        }
        // 遷移中・オプション中など、ゲームが止まっている間は動かさない
        if (Time.timeScale <= 0f)
        {
            return;
        }

        ReadInput();
        Smooth();
        Apply();
    }

    private void ReadInput()
    {
        Mouse mouse = Mouse.current;
        Keyboard kb = Keyboard.current;

        // ---- 回転 ----
        // Q / E
        if (kb != null)
        {
            float yawInput = 0f;
            if (kb.qKey.isPressed)
            {
                yawInput -= 1f;
            }
            if (kb.eKey.isPressed)
            {
                yawInput += 1f;
            }

            //if (returnToCenterOnRelease)
            //{
            //    yawTarget = yawInput * maxYaw;
            //}
            if (yawInput != 0f)
            {
                yawTarget = Mathf.Clamp(yawTarget + yawInput * keyRotateSpeed * Time.deltaTime, -maxYaw, maxYaw);
            }
        }

        // 左ドラッグ
        if(mouse != null)
        {
            if(IsAnyCardDragging())
            {
                isDragRotating = false;
            }
            if(mouse.leftButton.wasPressedThisFrame &&  !IsPointerOverInteractive(mouse.position.ReadValue()))
            {
                isDragRotating = true;
            }

            if (isDragRotating)
            {
                Vector2 delta = mouse.delta.ReadValue();
                float sign = dragFollowsMouse ? 1f : -1f;

                // 左右
                yawTarget = Mathf.Clamp(yawTarget + delta.x * dragSensitivity * sign, -maxYaw, maxYaw);

                // 上下
                pitchTarget = Mathf.Clamp(pitchTarget - delta.y * pitchSensitivity * sign, -maxPitchUp, maxPitchDown);
            }
        }

        // ---- 移動 ----
        if (kb != null)
        {
            float h = 0f, v = 0f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed)
            {
                h += 1f;
            }
            if (kb.aKey.isPressed || kb.rightArrowKey.isPressed)
            {
                h -= 1f;
            }
            if (kb.wKey.isPressed || kb.rightArrowKey.isPressed)
            {
                v += 1f;
            }
            if (kb.sKey.isPressed || kb.rightArrowKey.isPressed)
            {
                v -= 1f;
            }

            if (h != 0f || v != 0f)
            {
                Vector2 dir = new Vector2(h, v);
                if (dir.sqrMagnitude > 1f)
                {
                    dir.Normalize();
                }

                // 首を振っている間は、今向いている方向を前にする
                Vector3 rotated = Quaternion.Euler(0f, yawCurrent, 0f) * new Vector3(dir.x, 0f, dir.y);

                panTarget += new Vector2(rotated.x, rotated.z) * (moveSpeed * Time.deltaTime);
                panTarget.x = Mathf.Clamp(panTarget.x, -panLeft, panRight);
                panTarget.y = Mathf.Clamp(panTarget.y, -panBack, panForward);
            }

        }

        // ---- ズーム ----
        if (mouse != null)
        {
            float scroll = mouse.scroll.ReadValue().y;
            if (scroll != 0f && !IsZoomBlocked(mouse))
            {
                // 環境によって値の大きさが違うので、向きだけを使って1目盛り分動かす
                zoomTarget += Mathf.Sign(scroll) * zoomStep;
                zoomTarget = Mathf.Clamp(zoomTarget, -zoomOutMax, zoomInMax);
            }
        }
    }

    /// <summary>
    /// カードをつかんでいるか
    /// </summary>
    /// <returns></returns>
    private bool IsAnyCardDragging()
    {
        foreach(CardDrag card in CardDrag.DraggingCards)
        {
            if(card != null && card.IsDragging)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// ズームを無効にする条件
    /// ・マウスがカードの上にある
    /// ・マウスの左ボタンを押している(カードのドラッグ中を含む)
    /// </summary>
    private bool IsZoomBlocked(Mouse mouse)
    {
        if (!blockZoomOverCards)
        {
            return false;
        }
        if (mouse.leftButton.isPressed)
        {
            return true;
        }
        return IsPointerOverCard(mouse.position.ReadValue());
    }

    private bool IsPointerOverCard(Vector2 screenPos)
    {
        if (EventSystem.current == null)
        {
            return false;
        }

        PointerEventData data = new PointerEventData(EventSystem.current) { position = screenPos };
        uiHits.Clear();
        EventSystem.current.RaycastAll(data, uiHits);

        foreach (RaycastResult hit in uiHits)
        {
            if (hit.gameObject.GetComponentInParent<CardDrag>() != null)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// マウスがカードかボタンの上にあるか
    /// </summary>
    private bool IsPointerOverInteractive(Vector2 screenPos)
    {
        foreach(RaycastResult hit in RaycastUI(screenPos))
        {
            if(hit.gameObject.GetComponentInParent<CardDrag>() != null)
            {
                return true;
            }
            if(hit.gameObject.GetComponentInParent<Selectable>() != null)
            {
                return true;
            }
        }
        return false;
    }

    private List<RaycastResult> RaycastUI(Vector2 screenPos)
    {
        uiHits.Clear();
        if(EventSystem.current == null)
        {
            return uiHits;
        }

        PointerEventData data = new PointerEventData(EventSystem.current)
        {
            position = screenPos
        };
        EventSystem.current.RaycastAll(data, uiHits);
        return uiHits;
    }

    private void Smooth()
    {
        if (smoothing <= 0f)
        {
            panCurrent = panTarget;
            zoomCurrent = zoomTarget;
            yawCurrent = yawTarget;
            pitchCurrent = pitchTarget;
            return;
        }

        // フレームレートに依存しない補間
        float t = 1f - Mathf.Exp(-smoothing * Time.deltaTime);
        panCurrent = Vector2.Lerp(panCurrent, panTarget, t);
        zoomCurrent = Mathf.Lerp(zoomCurrent, zoomTarget, t);
        yawCurrent = Mathf.Lerp(yawCurrent, yawTarget, t);
        pitchCurrent = Mathf.Lerp(pitchCurrent, pitchTarget, t);
    }

    private void Apply()
    {
        // 首振り：基準の向きにワールドの上方向周りの回転を足す
        Quaternion rotation = Quaternion.Euler(baseEuler.x + pitchCurrent, baseEuler.y + yawCurrent, 0f);

        Quaternion zoomRotation = Quaternion.Euler(baseEuler.x, baseEuler.y + yawCurrent, 0f);

        // GameManager が localPosition でカメラを置いているので、合わせる
        Vector3 pan = flatRotation * new Vector3(panCurrent.x, 0f, panCurrent.y);
        Vector3 zoom = rotation * Vector3.forward * zoomCurrent;

        cameraTransform.localRotation = rotation;
        cameraTransform.localPosition = basePosition + pan + zoom;
    }

    private void OnDrawGizmosSelected()
    {
        if (cameraTransform == null)
        {
            return;
        }

        Quaternion flat = Quaternion.Euler(0f, cameraTransform.rotation.eulerAngles.y, 0f);
        Vector3 origin = cameraTransform.position;

        Vector3 a = origin + flat * new Vector3(-panLeft, 0f, panForward);
        Vector3 b = origin + flat * new Vector3(panRight, 0f, panForward);
        Vector3 c = origin + flat * new Vector3(panRight, 0f, -panBack);
        Vector3 d = origin + flat * new Vector3(-panLeft, 0f, -panBack);

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(a, b);
        Gizmos.DrawLine(b, c);
        Gizmos.DrawLine(c, d);
        Gizmos.DrawLine(d, a);

    }
}
