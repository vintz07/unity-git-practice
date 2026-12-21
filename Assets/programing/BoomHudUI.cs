using TMPro;
using UnityEngine;

public class BoomHudUI : MonoBehaviour
{
    public PlayerController player;
    public TMP_Text boomText;

    private int lastBoom = -1;
    private int lastMax = -1;

    void Update()
    {
        if (player == null || boomText == null)
            return;

        int effectiveMax = Mathf.Max(player.maxBoom, player.boomRequiredToCast);

        if (player.boom != lastBoom || effectiveMax != lastMax)
        {
            lastBoom = player.boom;
            lastMax = effectiveMax;
            RefreshText(effectiveMax);
        }
    }

    private void RefreshText(int effectiveMax)
    {
        if (player.boom >= player.boomRequiredToCast)
            boomText.text = $"BOOM READY! ({player.boom}/{effectiveMax}) [B]";
        else
            boomText.text = $"Boom: {player.boom}/{effectiveMax}";
    }
}