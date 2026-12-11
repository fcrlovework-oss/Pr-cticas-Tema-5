using System;
using System.Collections.Generic;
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

        public event Action <ItemsInventario, ItemsInventario> AlCombinarItems;
        #endregion

        #region Campos:
        #endregion

        #region Atributos Privados:
        private bool _confirmacionVenta;
        #endregion

        #region Métodos Básicos:

        #endregion

        #region Métodos Públicos:
        //Este metodo detalla los valores concretos de cada item en su descripción:
        public void ActualizarDescripcion(string textoAñadido)
        {
            if (!Descripcion.Contains(textoAñadido))
            {
                Descripcion += textoAñadido;
            }
        }

        //Metodo para vender:
        public void Vender(TextMeshProUGUI textoVenta)
        {
            textoVenta.text = "¡Ganaste " + Precio + " monedas!";
        }

        //Metodo para combinar Items:
        public void Combinar(BotonItemInventario[] itemsInventario, TextMeshProUGUI descripcionTexto, ItemsInventario[] itemsPartida)
        {
            //Asignamos un objeto resultante en caso de que el combinado sea un contenedor.
            ItemEspecialElegido(itemsPartida);

            //Revisamos que ambos items esten cubiertos, combinable y resultante.
            if (ObjetoCombible != null && ObjetoResultante != null)
            {
                Debug.Log(ObjetoCombible.Nombre);
                for (int i = 0; i < itemsInventario.Length; i++)
                {
                    if (itemsInventario[i] != null)
                    {
                        if (itemsInventario[i].ItemInventario.Nombre == ObjetoCombible.Nombre)
                        {
                            Debug.Log(ObjetoCombible.Nombre + "1");
                            descripcionTexto.text = "Has conseguido un item " + ObjetoResultante.Nombre + " combinando " + Nombre + " con " + ObjetoCombible.Nombre + "!";
                            AlCombinarItems?.Invoke(ObjetoResultante, itemsInventario[i].ItemInventario);
                            break;
                        }
                        else if(this is IUsarItemOrbe itemUsable)
                        {
                            itemUsable.Usar(descripcionTexto);
                        }
                        else descripcionTexto.text = "No tienes el Item combinable...";
                    }
                }                   
            }
            else Debug.LogError("Algun items de combinacion es null" + ObjetoCombible.Nombre);
        }

        private void ItemEspecialElegido(ItemsInventario[] itemsPartida)
        {
            //Asignamos un objeto resultante en caso de que el combinado sea un contenedor.
            if (ObjetoResultante == null)
            {
                if (ItemEspecial && ObjetoCombible is ItemsContenedores itemContenedor)
                {
                    int itemAleatorio = UnityEngine.Random.Range(0, itemContenedor.ObjetosContenidos.Length);
                    ObjetoResultante = itemContenedor.ObjetosContenidos[itemAleatorio];
                }
            }
        }

        #endregion
    }
}

