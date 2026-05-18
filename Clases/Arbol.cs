using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Arbol
    {
        public Nodo raizPrincipal = null;
        public void Insertar(ref Nodo raiz, int dato)
        {
            if (raiz == null)
            {
                Nodo nuevo = new Nodo();
                nuevo.dato = dato;

                raiz = nuevo;

            }
            else
            {
                if (dato < raiz.dato)
                {
                    //izq
                    Insertar(ref raiz.izq, dato);
                }
                else if (dato > raiz.dato)
                {
                    //der
                    Insertar(ref raiz.der, dato);
                }
                else
                {
                    Console.WriteLine("Dato duplicado");
                }


            }
        }

        public void DibujarArbol(Nodo raiz, int nivel)
        {
            if (raiz != null)
            {
                DibujarArbol(raiz.der, nivel + 1);
                for (int i = 0; i < nivel; i++)
                {
                    Console.Write("  ");
                }
                Console.WriteLine(raiz.dato);
                DibujarArbol(raiz.izq, nivel + 1);
            }
        }


        public void PreOrden(Nodo raiz)
        {
            if (raiz!=null)
            {
                Console.WriteLine(raiz.dato);
                PreOrden(raiz.izq);
                PreOrden(raiz.der);
            }
            //muere la recursividad
        }
        public void PostOrder(Nodo raiz)
        {
            PostOrder(raiz.izq);
            PostOrder(raiz.der);
            Console.WriteLine(raiz.dato);

        }
        public void Inorder(Nodo raiz)
        {
            Inorder(raiz.izq);
            Console.WriteLine(raiz.dato);
            Inorder(raiz.der);
            

        }
        public void Buscar(ref Nodo raiz, int dato)
        {
            if (raiz == null)
            {
                Console.WriteLine("Valor no encontrado")

            }
            else
            {
                if (dato < raiz.dato)
                {
                    //izq
                    Buscar(ref raiz.izq, dato);
                }
                else if (dato > raiz.dato)
                {
                    //der
                    Buscar(ref raiz.der, dato);
                }
                else
                {
                    Console.WriteLine("Dato duplicado");
                }


            }
        }
    }
}
