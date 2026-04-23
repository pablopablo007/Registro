using System;
using System.Linq;
using Microsoft.Maui.Controls;

namespace Registro.Views;

public partial class Registro : ContentPage
{
    public Registro()
    {
        InitializeComponent();

        // 🔹 Tipo de identificación
        IdTypePicker.SelectedIndex = 0;

        // 🔹 Carreras
        CarreraPicker.ItemsSource = new string[]
        {
            "Desarrollo de Software",
            "Gastronomía",
            "Telecomunicaciones y Redes",
            "Electricidad"
        };

        // 🔹 Modalidad
        ModalidadPicker.ItemsSource = new string[]
        {
            "Matutina",
            "Vespertina"
        };

        // 🔹 Campus
        CampusPicker.ItemsSource = new string[]
        {
            "San Blas",
            "Huaynacápac"
        };
    }

    private async void OnEnviarClicked(object sender, EventArgs e)
    {
        string tipo = IdTypePicker.SelectedItem?.ToString();
        string numero = IdNumberEntry.Text;

        // 🔴 Validación de documento según tipo
        if (string.IsNullOrEmpty(numero))
        {
            await DisplayAlert("Error", "Ingrese número de identificación", "OK");
            return;
        }

        if (tipo == "CÉDULA" && !ValidarCedula(numero))
        {
            await DisplayAlert("Error", "Cédula inválida", "OK");
            return;
        }

        if (tipo == "RUC" && numero.Length != 13)
        {
            await DisplayAlert("Error", "RUC inválido (debe tener 13 dígitos)", "OK");
            return;
        }

        if (tipo == "PASAPORTE" && numero.Length < 5)
        {
            await DisplayAlert("Error", "Pasaporte inválido", "OK");
            return;
        }

        // 🔴 Validación correos
        if (CorreoEntry.Text != ConfirmarCorreoEntry.Text)
        {
            await DisplayAlert("Error", "Los correos no coinciden", "OK");
            return;
        }

        // 🔴 Validación campos obligatorios
        if (string.IsNullOrWhiteSpace(NombresEntry.Text) ||
            string.IsNullOrWhiteSpace(ApellidoPaternoEntry.Text) ||
            CarreraPicker.SelectedItem == null ||
            ModalidadPicker.SelectedItem == null ||
            CampusPicker.SelectedItem == null)
        {
            await DisplayAlert("Error", "Complete todos los campos", "OK");
            return;
        }

        // ✅ RESUMEN FINAL
        string resumen = $@"
Hola {NombresEntry.Text} 👋

Tu inscripción fue exitosa:

🆔 Documento: {tipo} - {numero}
👤 Nombre: {NombresEntry.Text} {ApellidoPaternoEntry.Text} {ApellidoMaternoEntry.Text}

📌 Carrera: {CarreraPicker.SelectedItem}
🕒 Modalidad: {ModalidadPicker.SelectedItem}
📍 Campus: {CampusPicker.SelectedItem}

📞 Teléfono: {TelefonoEntry.Text}
📧 Correo: {CorreoEntry.Text}
";

        await DisplayAlert("Registro Exitoso", resumen, "OK");
    }

    // 🔥 VALIDACIÓN DE CÉDULA ECUATORIANA
    private bool ValidarCedula(string cedula)
    {
        if (string.IsNullOrEmpty(cedula) || cedula.Length != 10)
            return false;

        if (!cedula.All(char.IsDigit))
            return false;

        int provincia = int.Parse(cedula.Substring(0, 2));
        if (provincia < 1 || provincia > 24)
            return false;

        int tercerDigito = int.Parse(cedula[2].ToString());
        if (tercerDigito >= 6)
            return false;

        int suma = 0;

        for (int i = 0; i < 9; i++)
        {
            int num = int.Parse(cedula[i].ToString());

            if (i % 2 == 0)
            {
                num *= 2;
                if (num > 9)
                    num -= 9;
            }

            suma += num;
        }

        int digitoVerificador = (10 - (suma % 10)) % 10;

        return digitoVerificador == int.Parse(cedula[9].ToString());
    }
}