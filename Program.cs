using POO_en_Grupos;

internal class Program
{
    private static void Main(string[] args)
    {
        SalaComun salaComun = new SalaComun("Sala Comun", 300, "Sotano Edificio 1", true);
        Laboratorio laboratorio = new Laboratorio("Laboratorio", 50, "Edificio 2", true);
        Auditorio auditorio = new Auditorio("Auditorio", 1000, "Edificio Central", true);

        
        Clase eventoUno = new Clase("Clase Magistral", "Jose Manuel", "Matematica 2");
        Clase eventoDos = new Clase("Clase Magistral", "Marcos", "Historia del Arte");
        Conferencia eventoTres = new Conferencia("Estado de Animo", "Decano de la Facultad", "Solo para personal de mantenimiento");
        Practica eventoCuatro = new Practica("Programacion", "Ingeniero Jonatan", "Solo estudiantes del segundo semestre");       
        
        GestorDeReservas gestionReservas = new GestorDeReservas();

        
        gestionReservas.AgregarReserva(new Reserva(salaComun, eventoUno));
        gestionReservas.AgregarReserva(new Reserva(salaComun, eventoDos));
        gestionReservas.AgregarReserva(new Reserva(laboratorio, eventoUno));
        gestionReservas.AgregarReserva(new Reserva(auditorio, eventoTres));
        gestionReservas.AgregarReserva(new Reserva(laboratorio, eventoCuatro));

        gestionReservas.ListarReservas();
        Console.ReadLine();
    }
}