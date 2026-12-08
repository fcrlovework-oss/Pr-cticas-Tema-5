using System;
using TMPro;
using UnityEngine;

namespace ItemsOrbeDeseos
{
    [CreateAssetMenu(fileName = "Nuevo Item", menuName = "La Orbe de los Deseos/Crear Item Inventario/Armas")]
    public class ItemsArmas : ItemsInventario, IUsarItemOrbe
    {
        #region Propiedades:
        [field: SerializeField] public int Energia { get; set; }
        [field: SerializeField] public int Daño { get; set; }

        public event Action<int> AlUsarElItem;
        #endregion

        #region Campos:
        private bool _dañaOCura;
        #endregion

        #region Atributos Privados:
        private void Awake()
        {
            Descripcion = Nombre + ": Esta arma puede darte " + Energia + " puntos de Energia o herirte con " + Daño + " puntos de daño. \nPuedes venderla por " + Precio + " monedas.";
        }
        #endregion

        #region Métodos Básicos:

        #endregion

        #region Métodos Públicos:
        public void Usar(TextMeshProUGUI DescripcionUso)
        {
            _dañaOCura = UnityEngine.Random.value < 0.5f;
            if(_dañaOCura) //Cura
            {
                AlUsarElItem?.Invoke(Energia);
                DescripcionUso.text = "¡Recibiste " + Energia + " puntos de energía!.";
            } 
            else if(_dañaOCura == false) //Daña
            {
                AlUsarElItem?.Invoke(-Daño);
                DescripcionUso.text = "¡Recibiste " + Energia + " puntos de daño!.";
            }
        }
        #endregion
    }

}
