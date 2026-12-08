using ItemsOrbeDeseos;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ItemsContenedores : ItemsInventario, IUsarItemContenedor
{
    #region Atributos Públicos:
    [field: SerializeField]public int NumeroObjetosObtenibles {  get; set; }

    [Header("Llenar este apartado solo si es un contenedor especial")]
    [field: SerializeField]public ItemsInventario[] ObjetosContenidos {  get; set; }

    public event Action<ItemsInventario[]> AlAbrirContenedor;

    #endregion

    #region Atributos Privados:
    private List <ItemsInventario> _itemsAlmacenados = new List <ItemsInventario>();
    private int _espaciosLibresInventario;
    private ItemsInventario[] _itemsObtenidos;

    private string _descripcionAAñadir;
    #endregion

    #region Atributos Privados:
    //array de items en base a dificultad.
    #endregion

    #region Métodos Básicos:
    private void Awake()
    {
        _descripcionAAñadir = "\nPuedes venderlo por " + Precio + " monedas.";
        ActualizarDescripcion(_descripcionAAñadir);

        _itemsObtenidos = new ItemsInventario[NumeroObjetosObtenibles];
    }
    #endregion

    #region Métodos Públicos:
    public void Usar_Abrir(ItemsInventario[] ItemsTotalesPartida, TextMeshProUGUI textoDescripcion, BotonItemInventario[] arrayBotonesItems)
    {
        if (!ItemEspecial)
        {
            //Comprobamos que hay espacio en nuestro inventario para recibir los items del objeto contenedor.
            for(int i = 0; i < arrayBotonesItems.Length; i++)
            {
                if (arrayBotonesItems[i] == null) _espaciosLibresInventario += 1;
            }
            if (_espaciosLibresInventario >= NumeroObjetosObtenibles - 1) //ponemos -1 para contar el espacio del propio Item ya que desaparecerá.
            {
                //Creamos una lista con las posibilidades de items objtenibles:
                for (int i = 0; i < ItemsTotalesPartida.Length; i++)
                {
                    if (ItemsTotalesPartida[i].Dificultad == Dificultad)
                    {
                        if(ItemsTotalesPartida[i] is not IUsarItemContenedor)
                        _itemsAlmacenados.Add(ItemsTotalesPartida[i]);
                    }
                }

                //Recorremos la lista anterior eligiendo un item aleatorio tantas veces como items pueda dar el contenedor.
                textoDescripcion.text = "Has conseguido los siguientes Items: ";
                for (int i = 0; i < _itemsObtenidos.Length; i++)
                {
                    if (_itemsObtenidos[i] == null)
                    {
                        int numeroElegido = UnityEngine.Random.Range(0, _itemsAlmacenados.Count);
                        _itemsObtenidos[i] = _itemsAlmacenados[numeroElegido];

                        //Describimos los items obtenidos:
                        if(i == 0)
                        {
                            textoDescripcion.text += _itemsObtenidos[i].Nombre;
                        } 
                        else if(i != 0 && i!= NumeroObjetosObtenibles - 1)
                        {
                            textoDescripcion.text += ", " + _itemsObtenidos[i].Nombre;

                        }
                        else if (i == NumeroObjetosObtenibles - 1)
                        {
                            textoDescripcion.text += " y " + _itemsObtenidos[i].Nombre;
                        }
                    }
                }
                AlAbrirContenedor?.Invoke(_itemsObtenidos);
            }
            else
            {
                textoDescripcion.text = "No tienes espacio suficiente para recibir los items que contiene en su interior.";
            }    
            _espaciosLibresInventario = 0;

        }
        else textoDescripcion.text = "No consigues abrirlo...";
    }
    #endregion
}
