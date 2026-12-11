using System;
using System.Collections.Generic;
using System.Text;

namespace IMC_MVVM_JFMR.Models
{
    public class Alumno
    {
        //Datos numericos necesarios para el calculo
        public double calificacion1 { get; set; }
        public double calificacion2 { get; set; }
        public double calificacion3 { get; set; }

        //devolver el promedio usando los datos pertenecientes al alumno
        public double Promedio()
        {
            return (calificacion1 + calificacion2 + calificacion3) / 3;
        }
        public string Resultado()
        {
            if (Promedio() <= 7)
            {
                return "no acreditado";
            }
            else if (Promedio() > 7 && Promedio() < 8)
            {
                return "suficiente";
            }
            else if (Promedio() >= 8 && Promedio() < 9)
            {
                return "bien";
            }
            else if (Promedio() >= 9 && Promedio() < 10)
            {
                return "bueno";
            }
            else
            {
                return "excelente";
            }
        }
    }
}
