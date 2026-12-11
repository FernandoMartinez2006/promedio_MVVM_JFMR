using IMC_MVVM_JFMR.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace IMC_MVVM_JFMR.ViewModels
{
    public class PromedioViewModel : INotifyPropertyChanged
    {
        // los entry capturan texto, incluso si son numeros
        private string cal1 = "";
        private string cal2 = "";
        private string cal3 = "";
        private string promedio = "";
        public string Cal1
        {
            get => cal1;
            set
            {
                cal1 = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Cal1)));
            }
        }

        public string Cal2
        {
            get => cal2;
            set
            {
                cal2 = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Cal2)));
            }
        }

        public string Cal3
        {
            get => cal3;
            set
            {
                cal3 = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Cal3)));
            }
        }
        public string Promedio
        {
            get => promedio;
            set
            {
                promedio = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Promedio)));
            }
        }

        //El Boton usará este comando mediante binding
        public ICommand CalcularPromedioCommand { get; }
        public PromedioViewModel()
        {
            //al ejecutar el comando se llama a calcular
            CalcularPromedioCommand = new Command(Calcular);
        }
        //Binding Escucha el evento
        public event PropertyChangedEventHandler? PropertyChanged;

        public void Calcular()
        {
            //validamos cada campo por separado
            double cal1;
            bool cal1Valido = double.TryParse(Cal1, out cal1);
            if (cal1Valido == false || !double.IsFinite(cal1) || cal1 < 0 || cal1 > 10)
            {
                Promedio = "Escribe una calificación valida entre 0 y 10";
                return; // termina sin calcular

            }
            double cal2;
            bool cal2Valido = double.TryParse(Cal2, out cal2);
            if (cal2Valido == false || !double.IsFinite(cal2) || cal2 < 0 || cal2 > 10)
            {
                Promedio = "Escribe una calificación valida entre 0 y 10";
                return; // termina sin calcular
            }
            double cal3;
            bool cal3Valido = double.TryParse(Cal3, out cal3);
            if (cal3Valido == false || !double.IsFinite(cal3) || cal3 < 0 || cal3 > 10)
            {
                Promedio = "Escribe una calificación valida entre 0 y 10";
                return; // termina sin calcular
            }
            // Creamos el modelo y le asignamos los datos.
            Alumno alumno = new Alumno();
            alumno.calificacion1 = cal1;
            alumno.calificacion2 = cal2;
            alumno.calificacion3 = cal3;
            // El modelo realiza la operación.
            double promedio = alumno.Promedio();
            // Evitamos mostrar un resultado numérico inválido.
            if (!double.IsFinite(promedio))
            {
                Promedio = "Revisa las calificaciones.";
                return;
            }
            // F2 muestra el número con dos decimales.
            Promedio = "Tu promedio es: " + promedio.ToString("F2") + " - " + alumno.Resultado();
        }
    }
}