// Witch Hunt Coop — © 2026 Angel (Chile). Licencia MIT.
using UnityEngine;

namespace WitchHuntCoop
{
    /// (2026-12-07) Un jugador reportó que tras envenenarse y curarse en el agua la cámara siguió temblando fuerte.
    /// Arreglo de seguridad: al curarse, detiene toda sacudida de cámara del juego que haya quedado activa
    /// (CameraKick, CC_Camera, RFX4_CameraShake) y el temblor propio del mod, y anota en el registro qué encontró.
    public static class CamaraSegura
    {
        public static void Restablecer(Plugin plugin, string motivo)
        {
            var sb = new System.Text.StringBuilder("Cámara restablecida (" + motivo + "):");
            try
            {
                foreach (var k in Object.FindObjectsOfType<CameraKick>())
                {
                    var an = k.GetComponent<Animation>();
                    bool sonando = an != null && an.isPlaying;
                    sb.Append(" kick[anim=" + sonando + " pitch=" + k.CameraPitchAmt.ToString("0.00") + " yaw=" + k.CameraYawAmt.ToString("0.00") + " roll=" + k.CameraRollAmt.ToString("0.00") + "]");
                    if (sonando) an.Stop();
                    k.CameraPitchAmt = 0f; k.CameraYawAmt = 0f; k.CameraRollAmt = 0f;
                }
                foreach (var c in Object.FindObjectsOfType<RFX4_CameraShake>()) { sb.Append(" rfx4"); c.StopAllCoroutines(); }
                var campo = typeof(MH.CC_Camera).GetField("m_bStarted", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                foreach (var c in Object.FindObjectsOfType<MH.CC_Camera>())
                    if (campo != null && (bool)campo.GetValue(c)) { sb.Append(" cc_camera"); campo.SetValue(c, false); }
                Temblor.Detener();
            }
            catch (System.Exception e) { sb.Append(" error " + e.Message); }
            plugin.Log(sb.ToString());
        }
    }
}
