using UnityEngine;
using UnityEngine.EventSystems;

public class DropZone : MonoBehaviour, IDropHandler
{
    public string tipeYangDiterima;
    private DropZonePlopSound plopSound;

    void Start()
    {
        plopSound = GetComponent<DropZonePlopSound>();
    }

    public void OnDrop(PointerEventData eventData)
    {
        DraggableItem draggedItem = eventData.pointerDrag.GetComponent<DraggableItem>();

        if (draggedItem != null)
        {
            if (draggedItem.tipeBarang == tipeYangDiterima)
            {
                // Tambah skor
                GameManager.instance.TambahSkor(draggedItem.scoreValue);

                // Play SFX sampah masuk ke tempat yang benar
                if (MusicManager.Instance != null && MusicManager.Instance.sfxSampahMasuk != null)
                {
                    MusicManager.Instance.PlaySfx(MusicManager.Instance.sfxSampahMasuk);
                }

                // Play Plop sound (opsional, jika sudah ada)
                if (plopSound != null)
                {
                    plopSound.PlayPlop();
                }

                // Hancurkan objek sampah
                Destroy(draggedItem.gameObject);

                // Cek sampah lagi setelah sedikit delay
                Invoke("CekSampahLagi", 0.1f);
            }
            else
            {
                // Jika salah tempat, kembalikan objek ke posisi semula
                draggedItem.transform.SetParent(draggedItem.startParent);
                draggedItem.GetComponent<RectTransform>().anchoredPosition = draggedItem.startPosition;

                // Kurangi nyawa jika salah buang
                GameManager.instance.KurangiNyawa();
            }
        }
    }

    void CekSampahLagi()
    {
        GameManager.instance.CekDanSpawnLagi();
    }
}
