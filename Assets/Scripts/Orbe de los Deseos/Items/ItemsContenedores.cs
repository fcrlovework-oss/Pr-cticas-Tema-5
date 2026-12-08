using ItemsOrbeDeseos;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ItemsContenedores : ItemsInventario, IUsarItemContenedor
{
    #region Atributos Públicos:
    public int NumeroObjetosObtenibles {  get; set; }

    #endregion

    #region Atributos Privados:
    private List <ItemsInventario> _itemsAlmacenados = new List <ItemsInventario>();
    #endregion

    #region Atributos Privados:
    //array de items en base a dificultad.
    #endregion

    #region Métodos Básicos:
    private void Awake()
    {
        Descripcion += "\nPuedes venderlo por " + Precio + " monedas.";
    }
    #endregion

    #region Métodos Públicos:
    public void Usar_Abrir(ItemsInventario[] ItemsTotalesPartida, TextMeshProUGUI textoDescripcion)
    {
        if (!ItemEspecial)
        {
            for (int i = 0; i < ItemsTotalesPartida.Length; i++)
            {
                if (ItemsTotalesPartida[i].Dificultad == Dificultad)
                {
                    _itemsAlmacenados.Add(ItemsTotalesPartida[i]);
                }
            }

        }
        else textoDescripcion.text = "No consigues abrirlo...";
    }
    #endregion
}
