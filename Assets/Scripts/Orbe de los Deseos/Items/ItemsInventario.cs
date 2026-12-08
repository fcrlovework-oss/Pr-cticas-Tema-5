using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

namespace ItemsOrbeDeseos
{
    
    public class ItemsInventario : ItemsOrbe, IVenderItemOrbe, ICombinarItemOrbe
    {
        #region Atributos Públicos:
        [field: SerializeField] public int Precio { get; set; }
        [field: SerializeField] public bool ItemEspecial { get; set; }
        [field: SerializeField] public bool Combinable { get; set; }
        [field: SerializeField] public ItemsInventario ObjetoCombible { get; set; }
        [field: SerializeField] public ItemsInventario ObjetoResultante { get; set; }

        public event Action <ItemsInventario, BotonItemInventario[], ItemsInventario, ItemsInventario> AlCombinarItems;
        #endregion

        #region Campos:
        private bool _tienesItemParaCombinar;
        #endregion

        #region Atributos Privados:
        private bool _confirmacionVenta;
        #endregion

        #region Métodos Básicos:

        #endregion

        #region Métodos Públicos:
        public void Vender(TextMeshProUGUI textoVenta)
        {
            textoVenta.text = "¡Ganaste " + Precio + " monedas!";
        }

        
        public void Combinar(BotonItemInventario[] itemsInventario, ItemsInventario ItemActual, TextMeshProUGUI descripcionTexto)
        {
            if (ObjetoCombible != null && ObjetoResultante != null)
            {
                for (int i = 0; i < itemsInventario.Length; i++)
                {
                    if (itemsInventario[i].ItemInventario == ObjetoCombible) _tienesItemParaCombinar = true;
                }

                if (_tienesItemParaCombinar)
                {
                    descripcionTexto.text = "Has conseguido un item " + ObjetoResultante.Nombre + " combinando " + Nombre + " con " + ObjetoCombible.Nombre + "!";
                    AlCombinarItems?.Invoke(ObjetoResultante, itemsInventario, ItemActual, ObjetoResultante);

                }
                else descripcionTexto.text = "No tienes el Item combinable...";
            }
        }

        #endregion
    }
}

