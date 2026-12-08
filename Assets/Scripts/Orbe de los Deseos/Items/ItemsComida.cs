using System;
using TMPro;
using UnityEngine;


namespace ItemsOrbeDeseos
{
    [CreateAssetMenu(fileName = "Nuevo Item", menuName = "La Orbe de los Deseos/Crear Item Inventario/Comida")]
    public class ItemsComida : ItemsInventario, IUsarItemOrbe
    {
        #region Atributos Públicos:
        [field: SerializeField] public int Energia { get; set; }

        public event Action<int> AlUsarElItem;
        #endregion

        #region Atributos Privados:

        #endregion

        #region Métodos Básicos:
        private void Awake()
        {
            Descripcion += " obtendrás " + Energia + " puntos de Energia. \nPuedes verderlo por " + Precio + " monedas.";
        }
        #endregion

        #region Métodos Públicos:
        public void Usar(TextMeshProUGUI DescripcionUso)
	    {
            
            AlUsarElItem?.Invoke(Energia);
            DescripcionUso.text = "¡Recibiste " + Energia + " puntos de energía!.";
        }
	    #endregion
    }
}
