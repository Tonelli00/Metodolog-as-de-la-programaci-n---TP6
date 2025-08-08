/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 10/5/2025
 * Hora: 17:02
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practicas_MDPI
{
	
	public class FabricaDeAlumnoProxy:FabricaDeComparables
	{
		
		public override Comparable crearAleatorio() //Ahora sabe crear un alumno de forma aleatoria
		{
			return new AlumnoProxy(gen.stringAleatorio(),5); //Crea un alumno proxy(Va a ser un alumno decorado. )
		}
		
		public override Comparable crearPorTeclado() //Ahora sabe crear un alumno por teclado.
		{
			return new AlumnoProxy(lec.stringPorTeclado(),5);
		}
	}
}
