using System;
using System.Collections.Generic;

public class Coleccion
{
    private string nombreColeccion;
    private List<Figura> listaFiguras;

    public Coleccion(string nombreColeccion)
    {
        this.nombreColeccion = nombreColeccion;
        listaFiguras = new List<Figura>();
    }

    public string GetNombreColeccion() { return nombreColeccion; }
    public void SetNombreColeccion(string nombreColeccion) { this.nombreColeccion = nombreColeccion; }

    public void AñadirFigura(Figura fig)
    {
        listaFiguras.Add(fig);
    }

    public void SubirPrecio(double cantidad, string id)
    {
        foreach (Figura f in listaFiguras)
        {
            if (f.GetCodigo() == id)
            {
                f.SubirPrecio(cantidad);
            }
        }
    }

    public string ConCapa()
    {
        string resultado = "";
        foreach (Figura f in listaFiguras)
        {
            if (f.GetSuperHeroe().GetCapa())
            {
                resultado += f.ToString() + "\n";
            }
        }
        return resultado;
    }

    public Figura MasValioso()
    {
        if (listaFiguras.Count == 0) return null;

        Figura max = listaFiguras[0];

        foreach (Figura f in listaFiguras)
        {
            if (f.GetPrecio() > max.GetPrecio())
            {
                max = f;
            }
        }
        return max;
    }

    public double GetValorColeccion()
    {
        double total = 0;
        foreach (Figura f in listaFiguras)
        {
            total += f.GetPrecio();
        }
        return total;
    }

    public double GetVolumenColeccion()
    {
        double total = 0;
        foreach (Figura f in listaFiguras)
        {
            total += f.GetDimension().GetVolumen();
        }
        return total + 200;
    }

    public override string ToString()
    {
        string resultado = $"Colección: {nombreColeccion}\n";
        foreach (Figura f in listaFiguras)
        {
            resultado += f.ToString() + "\n";
        }
        return resultado;
    }
}