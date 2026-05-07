using System;
using System.Collections.Generic;
using IntroduccionCSharp.Models;

namespace IntroduccionCSharp.Services
public class PeliculasServices
{
	public PeliculasServices()
	{
		public List<Peliculas> ObtenerPeliculas()
		{
			var pelicula1 = new Peliculas()
			{
				titulo = "Interstellar",
				duracion = 169,
				Publicacion = new DateTime(2014, 11, 7),
				pais = "EEUU"
			};
			var pelicula2 = new Peliculas()
			{
				titulo = "The Matrix",
				duracion = 136,
				Publicacion = new DateTime(1999, 3, 31),
				pais = "EEUU"
			};

			return new List<Peliculas> { pelicula1, pelicula2 };


		}

	}
}
