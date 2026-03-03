using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Program
{
    static void Main()
    {
        int puerto = 5010;
        TcpListener servidor = new TcpListener(IPAddress.Any, puerto);

        try
        {
            servidor.Start();
            Console.WriteLine($"Servidor escuchando en el puerto {puerto}...");
            Console.WriteLine("Esperando cliente...");

            using (TcpClient cliente = servidor.AcceptTcpClient())
            {
                Console.WriteLine("Cliente conectado al servidor de Fernanda Rubi.");

                using (NetworkStream stream = cliente.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                {
                    string mensaje;

                    while (true)
                    {
                        mensaje = reader.ReadLine();

                        if (mensaje == null)
                            break;

                        Console.WriteLine($"Cliente: {mensaje}");

                        string respuesta = ProcesarComando(mensaje);

                        writer.WriteLine(respuesta);

                        if (mensaje.Trim().ToUpper() == "SALIR")
                            break;
                    }
                }
            }

            Console.WriteLine("Cliente desconectado.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            servidor.Stop();
        }

        Console.WriteLine("Servidor detenido.");
    }

    static string ProcesarComando(string comando)
    {
        comando = comando.Trim();

        if (comando.ToUpper() == "HOLA")
        {
            return "Hola, cliente 👋";
        }
        else if (comando.ToUpper() == "HORA")
        {
            return "Hora actual: " + DateTime.Now.ToString("HH:mm:ss");
        }
        else if (comando.ToUpper().StartsWith("MAYUS "))
        {
            string texto = comando.Substring(6);
            return texto.ToUpper();
        }
        else if (comando.ToUpper() == "SALIR")
        {
            return "Conexión cerrada.";
        }
        else
        {
            return "Comando no reconocido.";
        }
    }
}
