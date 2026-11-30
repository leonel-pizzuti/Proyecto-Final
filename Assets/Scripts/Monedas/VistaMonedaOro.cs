using UnityEngine;

namespace IncrementalExplosions.Monedas
{
    public class VistaMonedaOro : VistaMoneda
    {
        private static readonly Material MaterialCuerpo = CrearMaterial(
            new Color(0.82f, 0.58f, 0.12f),
            0.35f
        );

        public VistaMonedaOro(Transform transformMoneda) : base(
            transformMoneda,
            MaterialCuerpo,
            new Color(0.33f, 0.19f, 0.02f))
        {
        }
    }
}
