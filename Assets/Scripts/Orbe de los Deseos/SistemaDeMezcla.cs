using ItemsOrbeDeseos;
using System;
using System.Collections.Generic;
using UnityEngine;

public class SistemaDeMezcla : MonoBehaviour
{
    #region Atributos Públicos:
    public ItemsInventario ItemElegido {  get; set; }

    public event Action <ItemsInventario> ItemGenerado;

    #endregion

    #region Atributos Privados:
    [SerializeField] private ItemsInventario[] _ItemsTotales;
    [SerializeField] private List <ItemsInventario> _arrayItemsElegidos = new List<ItemsInventario>();
    private int _dificultadActual;

    #endregion

    #region Métodos Básicos:

    #endregion

    #region Métodos Personalizados Públicos:
    public void TomamosItemsTotales(ItemsInventario[] _ItemsInventario)
    {
        _ItemsTotales = new ItemsInventario[_ItemsInventario.Length];
        _ItemsTotales = _ItemsInventario;

    }

    public void MidiendoDificultadActual(ItemLuces[] lucesMezcladas)
    {
        for(int i = 0; i < lucesMezcladas.Length; i++)
        {
            if (lucesMezcladas[i].Dificultad == "Baja") _dificultadActual += 1; //baja + baja = 2. ; baja + media = 3 ; baja + alta = 5  
            if (lucesMezcladas[i].Dificultad == "Media") _dificultadActual += 2; //media + media = 4 ; media + alta = 6
            if (lucesMezcladas[i].Dificultad == "Alta") _dificultadActual += 4; //alta + alta = 8

        }
        ConfigurandoProbabilidadesItems();
    }

    public void EligiendoItemAleatorio()
    {
        do
        {
            int numero = UnityEngine.Random.Range(0, _arrayItemsElegidos.Count);
            ItemElegido = _arrayItemsElegidos[numero];
            Debug.Log("Tipo: " + ItemElegido.GetType().Name);
            Debug.Log("Dificultad: " + ItemElegido.Dificultad);
            Debug.Log("Es ItemsOtros: " + (ItemElegido is ItemsOtros));


        }
        while (ItemElegido.Dificultad == "Alta" && ItemElegido is ItemsOtros);
        _arrayItemsElegidos.Clear();

        ItemGenerado?.Invoke(ItemElegido);
    }
    #endregion

    #region Métodos Personalizados Privados:
    private void ConfigurandoProbabilidadesItems()
    {
        if (_dificultadActual == 2) // baja + baja
        {
            for (int i = 0; i < _ItemsTotales.Length; i++)
            {
                if (_ItemsTotales[i].Dificultad == "Baja")
                {
                    _arrayItemsElegidos.Add(_ItemsTotales[i]);
                }
            }
        }
        else if (_dificultadActual == 3) // baja + media
        {
            for (int i = 0; i < _ItemsTotales.Length; i++)
            {
                if (_ItemsTotales[i].Dificultad == "Baja" || _ItemsTotales[i].Dificultad == "Media")
                {
                    _arrayItemsElegidos.Add(_ItemsTotales[i]);
                }
            }
        }
        else if (_dificultadActual == 4) // media + media
        {
            for (int i = 0; i < _ItemsTotales.Length; i++)
            {
                if (_ItemsTotales[i].Dificultad == "Media")
                {
                    _arrayItemsElegidos.Add(_ItemsTotales[i]);
                }
            }
        }
        else if (_dificultadActual == 5) // baja + alta
        {
            for (int i = 0; i < _ItemsTotales.Length; i++)
            {
                if (_ItemsTotales[i].Dificultad == "Baja" || _ItemsTotales[i].Dificultad == "Media" || _ItemsTotales[i].Dificultad == "Alta")
                {
                    _arrayItemsElegidos.Add(_ItemsTotales[i]);
                }
            }
        }
        else if (_dificultadActual == 6) // media + alta
        {
            for (int i = 0; i < _ItemsTotales.Length; i++)
            {
                if (_ItemsTotales[i].Dificultad == "Media" || _ItemsTotales[i].Dificultad == "Alta")
                {
                    _arrayItemsElegidos.Add(_ItemsTotales[i]);
                }
            }
        }
        else if (_dificultadActual == 8) // alta + alta
        {
            for (int i = 0; i < _ItemsTotales.Length; i++)
            {
                if (_ItemsTotales[i].Dificultad == "Alta")
                {
                    _arrayItemsElegidos.Add(_ItemsTotales[i]);
                }
            }
        }
        else Debug.LogError("El valor de la Dificultad no encaja con ningun resultado posible: " + _dificultadActual);
        _dificultadActual = 0;
        EligiendoItemAleatorio();
    }
    
    #endregion
}
