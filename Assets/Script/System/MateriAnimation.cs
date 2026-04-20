using UnityEngine;
using DG.Tweening;
using System;
using System.Collections;

public class MateriPanelAnimator : MonoBehaviour
{
    [Header("UI Elements")]
    public RectTransform judul;
    public RectTransform misiButton;        // Tambahan
    public RectTransform tujuanButton;
    public RectTransform iceBreakingButton; // Tambahan
    public RectTransform kipasButton;       // Tambahan
    public RectTransform[] materiButtons;
    public RectTransform backButton;

    [Header("Posisi Awal Y")]
    public float posisiAwalYJudul = 900f;
    public float posisiAwalYMisiButton = 900f;        // Tambahan
    public float posisiAwalYTujuanButton = 900f;
    public float posisiAwalYIceBreakingButton = 900f; // Tambahan
    public float posisiAwalYKipasButton = 900f;       // Tambahan
    public float[] posisiAwalYMateriButtons = new float[3] { 900f, 900f, 900f };
    public float posisiAwalYBackButton = 900f;

    [Header("Posisi Akhir Y")]
    public float posisiAkhirYJudul = 0f;
    public float posisiAkhirYMisiButton = 0f;        // Tambahan
    public float posisiAkhirYTujuanButton = 0f;
    public float posisiAkhirYIceBreakingButton = 0f; // Tambahan
    public float posisiAkhirYKipasButton = 0f;       // Tambahan
    public float[] posisiAkhirYMateriButtons = new float[3] { 0f, 0f, 0f };
    public float posisiAkhirYBackButton = 0f;

    private void OnEnable()
    {
        // Optional
    }

    public void SetSemuaKePosisiAwal()
    {
        Debug.Log(">> Set semua posisi ke Y awal");
        SetAnchoredY(judul, posisiAwalYJudul);
        SetAnchoredY(misiButton, posisiAwalYMisiButton);
        SetAnchoredY(tujuanButton, posisiAwalYTujuanButton);
        SetAnchoredY(iceBreakingButton, posisiAwalYIceBreakingButton);
        SetAnchoredY(kipasButton, posisiAwalYKipasButton);

        for (int i = 0; i < materiButtons.Length; i++)
        {
            Debug.Log($"Set button {i} ke posisi Y: {posisiAwalYMateriButtons[i]}");
            SetAnchoredY(materiButtons[i], posisiAwalYMateriButtons[i]);
        }

        SetAnchoredY(backButton, posisiAwalYBackButton);
    }

    public IEnumerator MulaiAnimasi()
    {
        float durasi = 0.6f;
        Ease easing = Ease.OutCubic;

        // Step 1: Judul
        if (judul != null)
        {
            judul.DOKill();
            Tween t = judul.DOAnchorPosY(posisiAkhirYJudul, durasi).SetEase(easing);
            yield return t.WaitForCompletion();
        }

        // Step 2: Misi
        if (misiButton != null)
        {
            misiButton.DOKill();
            Tween t = misiButton.DOAnchorPosY(posisiAkhirYMisiButton, durasi).SetEase(easing);
            yield return t.WaitForCompletion();
        }

        // Step 3: Tujuan
        if (tujuanButton != null)
        {
            tujuanButton.DOKill();
            Tween t = tujuanButton.DOAnchorPosY(posisiAkhirYTujuanButton, durasi).SetEase(easing);
            yield return t.WaitForCompletion();
        }

        // Step 4: Ice Breaking
        if (iceBreakingButton != null)
        {
            iceBreakingButton.DOKill();
            Tween t = iceBreakingButton.DOAnchorPosY(posisiAkhirYIceBreakingButton, durasi).SetEase(easing);
            yield return t.WaitForCompletion();
        }

        // Step 5: Kipas
        if (kipasButton != null)
        {
            kipasButton.DOKill();
            Tween t = kipasButton.DOAnchorPosY(posisiAkhirYKipasButton, durasi).SetEase(easing);
            yield return t.WaitForCompletion();
        }

        // Step 6-8: Materi Buttons
        for (int i = 0; i < materiButtons.Length; i++)
        {
            RectTransform btn = materiButtons[i];
            if (btn != null)
            {
                btn.DOKill();
                float akhirY = posisiAkhirYMateriButtons[i];
                Tween t = btn.DOAnchorPosY(akhirY, durasi).SetEase(easing);
                yield return t.WaitForCompletion();
            }
        }

        // Step 9: Back Button
        if (backButton != null)
        {
            backButton.DOKill();
            Tween t = backButton.DOAnchorPosY(posisiAkhirYBackButton, durasi).SetEase(easing);
            yield return t.WaitForCompletion();
        }
    }

    public void AnimasiKeluar(Action onComplete)
    {
        judul?.DOAnchorPosY(posisiAwalYJudul, 0.4f).SetEase(Ease.InCubic);
        misiButton?.DOAnchorPosY(posisiAwalYMisiButton, 0.4f).SetEase(Ease.InCubic);
        tujuanButton?.DOAnchorPosY(posisiAwalYTujuanButton, 0.4f).SetEase(Ease.InCubic);
        iceBreakingButton?.DOAnchorPosY(posisiAwalYIceBreakingButton, 0.4f).SetEase(Ease.InCubic);
        kipasButton?.DOAnchorPosY(posisiAwalYKipasButton, 0.4f).SetEase(Ease.InCubic);

        for (int i = 0; i < materiButtons.Length; i++)
        {
            if (materiButtons[i] != null)
                materiButtons[i].DOAnchorPosY(posisiAwalYMateriButtons[i], 0.4f).SetEase(Ease.InCubic).SetDelay(i * 0.1f);
        }

        backButton?.DOAnchorPosY(posisiAwalYBackButton, 0.4f).SetEase(Ease.InCubic);

        DOVirtual.DelayedCall(0.6f + materiButtons.Length * 0.1f, () => onComplete?.Invoke());
    }

    private void SetAnchoredY(RectTransform rect, float y)
    {
        if (rect != null)
        {
            rect.DOKill();
            rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, y);
        }
    }
}
