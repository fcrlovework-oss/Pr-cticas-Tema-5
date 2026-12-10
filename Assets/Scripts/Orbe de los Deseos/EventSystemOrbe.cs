using ItemsOrbeDeseos;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class EventSystemOrbe : MonoBehaviour
{
    #region Campos Privados:
    [SerializeField] private UIControlerOrbe _uiOrbe;
    [SerializeField] private CopiasItems _copiandoItems;
    [SerializeField] private SitemaOrbe _mezclaIngredientes;
    [SerializeField] private SistemaDeMezcla _sistemaDeMezcla;
    [SerializeField] private Jugador _jugador;

    private bool _inventarioCompleto;
    private bool _tiendaCreada;
    #endregion

    #region Métodos Básicos:
    private void Start()
    {
        CopiandoItemsEInicializando();
        SubscripcionesAEventos();
    }
    #endregion

    #region Métodos Privados:
    private void CopiandoItemsEInicializando()
    {
        _copiandoItems.CopiandoItemsLuces(_copiandoItems._lucesPartida);
        _uiOrbe.BotonesIngredientes(_copiandoItems._lucesPartida);
        _copiandoItems.CopiandoItemsInventario(_copiandoItems.ItemsTotalesPartida);
        _sistemaDeMezcla.TomamosItemsTotales(_copiandoItems.ItemsTotalesPartida);
        _jugador.GestionandoEnergia(100);
        ActualizacionMonedasYEnergia();
    }
    private void SubscripcionesAEventos()
	{
		//1. Añadir y quitar ingrdientes Orbe:
        _uiOrbe.AñadesIngredienteALaOrbe += (luz, botonLuz, arrayBotones) => AñadesIngredienteOrbe(luz, botonLuz, arrayBotones);
        _mezclaIngredientes.DevuelvesIngredienteMezcla += (ItemMezcla, botonIngredienteItem) => DevuelvoIngredienteMezcla(ItemMezcla, botonIngredienteItem);

        //2. Al mezclar ingredientes y crear nuevos items:
        _uiOrbe.AlPulsarbotonMezcla += (botonIngrediente1, botonIngrediente2, botonMezcla, arrayInventario) => MezclamosIngredientes(botonIngrediente1, botonIngrediente2, botonMezcla, arrayInventario);
        _sistemaDeMezcla.ItemGenerado += (item) => AlGenerarItem(item);

        //3. Al Usar, vender y destruir items inventario:
        _uiOrbe.AlPulsarBotonUsar += (item, descripcionItemsText, arraybotonesItems) => AlUsarItem(item, descripcionItemsText, arraybotonesItems);
            
        
        _uiOrbe.AlPulsarBotonVender += (item, descripcionItemsText, arraybotonesItems) => AlVenderItem(item, descripcionItemsText, arraybotonesItems);
        SuscribiendomeALosEventosItems(_uiOrbe.ArrayBotonesInventario);

        //4. Configuraciones de la tienda:
        _uiOrbe.AlAccederALaTienda += (textoItemTienda) => AccedemosALaTienda(textoItemTienda);
        _uiOrbe.ComprandoLuz += (luz, textoTienda, arrayLuces) => ComprandoItem(luz, textoTienda, arrayLuces);

    }

    #region 1. Añadir y quitar ingrdientes Orbe:
    private void AñadesIngredienteOrbe(ItemLuces luz, BotonIngrediente botonLuz, BotonIngredientesMezcla[]arrayBotones )
	{
        _mezclaIngredientes.AñadoIngredienteALaOrbe(luz, botonLuz, arrayBotones);
    }
    
    private void DevuelvoIngredienteMezcla(BotonIngredientesMezcla ItemMezcla, BotonIngrediente botonIngredienteItem)
    {
        _mezclaIngredientes.DevuelvoIngrediente(ItemMezcla, botonIngredienteItem);
    }
    #endregion

    #region 2. Al mezclar ingredientes y crear nuevos items:
    private void MezclamosIngredientes(BotonIngredientesMezcla botonIngrediente1, BotonIngredientesMezcla botonIngrediente2, BotonMezclar botonMezcla, BotonItemInventario[] arrayInventario)
    {
        if(_jugador.EnergiaJugador >= 10)
        {
            ComprobarInventario(arrayInventario);
            if (_inventarioCompleto == false)
            {
                ItemLuces[] _arrayLuces = new ItemLuces[2];
                if (botonIngrediente1.ItemIngrediente != null && botonIngrediente2.ItemIngrediente != null)
                {
                    _arrayLuces[0] = botonIngrediente1.ItemIngrediente;
                    _arrayLuces[1] = botonIngrediente2.ItemIngrediente;
                    _mezclaIngredientes.TomamosIngredientes(_arrayLuces);
                    _sistemaDeMezcla.MidiendoDificultadActual(_arrayLuces);
                    botonIngrediente1.ItemIngrediente = null;
                    botonIngrediente2.ItemIngrediente = null;
                    _jugador.GestionandoEnergia(-10);
                    _uiOrbe.ActualizandoEnergiaYMonedasJugador(_jugador.EnergiaJugador, _jugador.Monedas);
                }
            } else _uiOrbe.CambiarDescripcionGeneral("Tu inventario está completo");


        } else _uiOrbe.CambiarDescripcionGeneral("No tienes energía suficiente");
    }
    private void AlGenerarItem(ItemsInventario itemGenerado)
    {
        _uiOrbe.CreandoBotonesInventario(itemGenerado);
    }

    private void alGenerarArraydeItems(ItemsInventario[] itemGenerado)
    {
        for(int i = 0; i< itemGenerado.Length; i++)
        {
            if (itemGenerado[i] != null) AlGenerarItem(itemGenerado[i]);
        }
    }

    private void ComprobarInventario(BotonItemInventario[] arrayAComprobar)
    {
        _inventarioCompleto = Array.TrueForAll(arrayAComprobar, boton => boton != null);
    }

    #endregion

    #region 3. Al Usar, vender y destruir items inventario:
    private void SuscribiendomeALosEventosItems(BotonItemInventario[] arrayBotonesItems)
    {
        for(int i = 0; i< _copiandoItems.ItemsTotalesPartida.Length; i++)
        {
            ItemsInventario item = _copiandoItems.ItemsTotalesPartida[i];
            if (item.Combinable == true && item is ICombinarItemOrbe)
            {
                //si es combinable
                item.AlCombinarItems += (itemResultante, itemCombinado) =>
                {
                    AlCombinarItems(itemResultante);
                    DestruirItem(arrayBotonesItems, item);
                    DestruirItem(arrayBotonesItems, item.ObjetoCombible);
                    _uiOrbe.LimpiarItemSeleccionado();
                    Debug.Log("Llega al final combinable");
                };
            }
            else if (item is IUsarItemOrbe ItemUsable)
            {
                //Si es tipo comida, otro especial o arma.
                ItemUsable.AlUsarElItem += (energia) => 
                {
                    UsarItemUsable(energia);
                    DestruirItem(arrayBotonesItems, item);
                    _uiOrbe.LimpiarItemSeleccionado();
                    Debug.Log("Llega al final usable");
                };
            }
                
            else if (item is IUsarItemContenedor itemContenedor)
            {
                //Si es tipo contenedor
                itemContenedor.AlAbrirContenedor += (arrayItemsObtenidos) => 
                {
                    alGenerarArraydeItems(arrayItemsObtenidos);
                    DestruirItem(arrayBotonesItems, item);
                    _uiOrbe.LimpiarItemSeleccionado();
                    Debug.Log("Llega al final contenedor");
                };
       
            }        
        }
    }
    private void AlUsarItem(ItemsInventario item, TextMeshProUGUI descripcionItemText, BotonItemInventario[] arrayBotonesItems)
    {
        if (item.Combinable == true && item is ICombinarItemOrbe itemCombinable)
        {
            //Si es combinable
            itemCombinable.Combinar(arrayBotonesItems, descripcionItemText, _copiandoItems.ItemsTotalesPartida);
            
        }
        else if(item is IUsarItemOrbe ItemUsable)
        {
            ItemUsable.Usar(descripcionItemText);
            
        }
        else if(item is IUsarItemContenedor itemContenedor)
        {
            //Si es tipo contenedor            
            itemContenedor.Usar_Abrir(_copiandoItems.ItemsTotalesPartida ,descripcionItemText, arrayBotonesItems);
            
        }
    }

    private void UsarItemUsable(int energia)
    {
        Debug.Log(_jugador.EnergiaJugador + "primero");
        _jugador.GestionandoEnergia(energia);
        ActualizacionMonedasYEnergia();
        Debug.Log(_jugador.EnergiaJugador + "segundo");
    }

    private void AlCombinarItems(ItemsInventario itemResultante)
    {
        AlGenerarItem(itemResultante);
    }
    private void AlVenderItem(ItemsInventario item, TextMeshProUGUI descripcionItemText, BotonItemInventario[] arrayBotonesItems)
    {
        if(item != null)
        {
            if (item is IVenderItemOrbe itemVendible)
            {
                itemVendible.Vender(descripcionItemText);
                _jugador.GestionandoMonedas(item.Precio);
                ActualizacionMonedasYEnergia();
                DestruirItem(arrayBotonesItems, item);
                _uiOrbe.LimpiarItemSeleccionado();
            }

        } else return;
    }

    private void DestruirItem(BotonItemInventario[] arrayBotonesItems, ItemsInventario itemAEliminar)
    {
        for(int i = 0; i < arrayBotonesItems.Length; i++)
        {
            if (arrayBotonesItems[i] !=null && arrayBotonesItems[i].ItemInventario.Nombre == itemAEliminar.Nombre)
            {
                Destroy(arrayBotonesItems[i].gameObject);
                arrayBotonesItems[i] = null;
                break;
            }
        }
    }

    private void ActualizacionMonedasYEnergia()
    {
        _uiOrbe.ActualizandoEnergiaYMonedasJugador(_jugador.EnergiaJugador, _jugador.Monedas);

    }
    #endregion

    #region 4. Configuraciones de la tienda:
    private void AccedemosALaTienda(TextMeshProUGUI textoItemTienda)
    {
        if(!_tiendaCreada)
        {
            _uiOrbe.BotonesTienda(_copiandoItems._lucesPartida, textoItemTienda);
            _tiendaCreada = true;
        }
    }

    private void ComprandoItem(ItemLuces luz, TextMeshProUGUI textoTienda, BotonIngrediente[] lucesIngredientes)
    {
        _jugador.GestionandoMonedas(-luz.PrecioDeCompra);
        textoTienda.text = "Compraste una " + luz.Nombre + " por " + luz.PrecioDeCompra + " monedas.";
        ActualizacionMonedasYEnergia();

        for(int i = 0; i< lucesIngredientes.Length; i++)
        {
            if (lucesIngredientes[i].ItemLuz.Nombre == luz.Nombre) lucesIngredientes[i].ItemLuz.Cantidad += 1;
        }

    }

    #endregion
    #endregion
}
