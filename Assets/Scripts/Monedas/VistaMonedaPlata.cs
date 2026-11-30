using UnityEngine;

namespace IncrementalExplosions.Monedas
{
    public class VistaMonedaPlata : VistaMoneda
    {
        private static readonly Material MaterialCuerpo = CrearMaterial(
            new Color(0.62f, 0.63f, 0.68f),
            0.35f
        );

        public VistaMonedaPlata(Transform transformMoneda) : base(
            transformMoneda,
            MaterialCuerpo,
            new Color(0.18f, 0.19f, 0.23f))
        {
        }
    }
}
