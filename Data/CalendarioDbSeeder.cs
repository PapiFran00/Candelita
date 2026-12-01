using CalendarioCande.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace CalendarioCande.Data;

public static class CalendarioDbSeeder
{
    public static async Task SeedAsync(CalendarioDbContext context)
    {
        try
        {
            await context.Database.EnsureCreatedAsync();
        }
        catch {}

        // Para PostgreSQL / Supabase donde la BD ya tiene esquemas internos:
        var creator = context.Database.GetService<IDatabaseCreator>() as IRelationalDatabaseCreator;
        if (creator != null)
        {
            try
            {
                await creator.CreateTablesAsync();
            }
            catch
            {
                // Tablas ya creadas
            }
        }

        var dias = new List<DiaContenido>
        {
            new()
            {
                NumeroDia = 1,
                Titulo = "Donde empezó todo... ✨",
                Subtitulo = "Nuestras primeras juntadas y miradas",
                Mensaje = "¡Bienvenida a tu calendario de diciembre, mi amor! Quería arrancar este viaje recordando el inicio de todo. El día que nos conocimos... bueno, en realidad vos me viste primero a mí y me hablaste unos días después 😉. Quién diría que desde esa primera charla y esas primeras juntadas tímidas íbamos a construir todo lo que tenemos hoy. Te amo con locura.",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/dia-1-primera-foto.jpg",
                FraseChistosa = "Menos mal que me hablaste vos, sino todavía estaríamos esperando 😂",
                FraseIntriga = "Una coincidencia del destino..."
            },
            new()
            {
                NumeroDia = 2,
                Titulo = "Razón #1 por la que te amo 💕",
                Subtitulo = "Tu sonrisa incondicional",
                Mensaje = "Amo cómo se te achinan los ojos cuando te reís de verdad y cómo lográs cambiarme el humor en medio segundo. Tenerte al lado hace que cualquier día pesado se vuelva liviano.",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/recuerdo-01.jpg",
                FraseIntriga = "Un detalle que me vuelve loco..."
            },
            new()
            {
                NumeroDia = 3,
                Titulo = "Vale por una Merienda 🥐✨",
                Subtitulo = "Para disfrutar juntos",
                Mensaje = "Este vale te da derecho a una merienda completa con las cosas ricas que más te gusten cuando vos decidas canjearlo. Descargalo o tocale canjear y me llega la notificación de reclamo.",
                Tipo = TipoContenido.Vale,
                EsVale = true,
                TituloVale = "Vale por una Merienda",
                DescripcionVale = "Válido para una merienda rica donde vos quieras, sin costo alguno.",
                CodigoVale = "VALE-MERIENDA-03",
                IconoVale = "bi-cup-hot",
                FraseIntriga = "Un mimo para tu tarde..."
            },
            new()
            {
                NumeroDia = 4,
                Titulo = "La primera cena con tus papas",
                Subtitulo = "El dia que fueron medicos 🩺 ",
                Mensaje = "¿Te acordás la primera vez que fui a tu casa? No solo estaban tus papás sino también los amigos de ellos. De la nada me sentaron, me midieron la presión y no pararon de boludearme en toda la noche... Sobreviví a la prueba de fuego con honores.",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/recuerdo-06.jpg",
                FraseChistosa = "Casi lo perdemos al nico",
                FraseIntriga = "Una prueba de fuego..."
            },
            new()
            {
                NumeroDia = 5,
                Titulo = "Complicidad de todos los días 🤍",
                Subtitulo = "La previa de un día muy especial...",
                Mensaje = "Me encanta la paz que me das cuando estamos los dos solos tirados charlando de cualquier pavada. Mañana es un día enorme para los dos, preparate...",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/recuerdo-03.jpg",
                FraseIntriga = "La previa de algo grande..."
            },
            new()
            {
                NumeroDia = 6,
                Titulo = "¡FELIZ 1er ANIVERSARIO!",
                Subtitulo = "6 de Diciembre: Tu egreso y el día que te dije que sí",
                Mensaje = "¡Feliz aniversario mi vida hermosa! Hoy hace exactamente un año que nos pusimos oficialmente de novios. Vos radiante en tu noche de egresada, y yo que después de hacerme el difícil mientras me pedías que seamos novios, por fin acepté lo evidente: que estaba perdidamente enamorado de vos y que sos la mujer de mi vida. Mirá acá abajo las fotos de esa noche inolvidable.",
                Tipo = TipoContenido.Galeria,
                EsEspecial = true,
                EtiquetaEspecial = "1 AÑO OFICIAL DE NOVIOS 💖",
                RutasFotos = "/media/fotos/dia-6-egresada-formal.jpg;/media/fotos/dia-6-fiesta-sombrero.jpg;/media/fotos/dia-6-abrazo-espalda.jpg;/media/fotos/dia-6-beso.jpg;/media/fotos/dia-6-abrazo-frente.jpg",
                FraseChistosa = "Valió la pena hacerme el difícil... mirá qué parejaza formamos 😍",
                FraseIntriga = "Tu noche mágica..."
            },
            new()
            {
                NumeroDia = 7,
                Titulo = "Vale Spa: Masaje Antiestrés de 5 min 💆‍♀️🕯️",
                Subtitulo = "Sesión de relax exclusiva",
                Mensaje = "Válido para un masaje de hombros y espalda. Cero quejas de Fran garantizadas pero luego le tenes que hacer masajes a el por 30 min.",
                Tipo = TipoContenido.Vale,
                EsVale = true,
                TituloVale = "Vale por 5 minutos de masajes relajantes para vos",
                DescripcionVale = "Canjeable en cualquier momento en el que el cansancio o el estrés ataquen.",
                CodigoVale = "VALE-MASAJE-07",
                IconoVale = "bi-flower1",
                FraseIntriga = "Tiempo de desconectar..."
            },
            new()
            {
                NumeroDia = 8,
                Titulo = "El drama de la salida a bailar 🎭😭",
                Subtitulo = "Un clásico de nuestra historia",
                Mensaje = "¿Cómo olvidar ese día que te pusiste a llorar e hiciste tremendo drama solo porque yo quería ir a bailar un ratito con los chicos? Te miraba y no sabía si reírme o abrazarte fuerte. Al final te amo así, con drama incluido y todo.",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/recuerdo-04.jpg",
                FraseChistosa = "Premio Óscar a la mejor actriz dramática de mi corazón 🏆",
                FraseIntriga = "Una escena de película..."
            },
            new()
            {
                NumeroDia = 9,
                Titulo = "Tu Banda Sonora Favorita 🎧🔥",
                Subtitulo = "Milo J, Duki, Ysy A y Omar Courtz",
                Mensaje = "Nuestras salidas en auto vos cantando a los gritos, los mates escuchando trap y esos temas que te gustan a vos nomas pero a mi me encanta verte cantar.",
                Tipo = TipoContenido.Musica,
                RutasFotos = "/media/fotos/recuerdo-05.jpg",
                FraseIntriga = "El ritmo que nos une..."
            },
            new()
            {
                NumeroDia = 10,
                Titulo = "El día del estilista estrella 💇‍♀️😂",
                Subtitulo = "Peluquería Fran: 1 estrella en Google Maps",
                Mensaje = "¿Te acordás cuando te corté el pelo? Tu cara en el espejo al terminar decía absolutamente todo: '¿Qué me hiciste, Francisco?' jajaja. Gracias por confiarme hasta tu pelo, aunque el resultado haya sido... cuestionable.",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/anecdota-corte-de-pelo.jpg",
                FraseChistosa = "Por suerte el pelo crece y mi amor por vos también 😂",
                FraseIntriga = "Un voto de confianza ciega..."
            },
            new()
            {
                NumeroDia = 11,
                Titulo = "Aventuras de a dos 🚀",
                Subtitulo = "Cualquier lugar con vos es el mejor plan",
                Mensaje = "No importa si es una fiesta de gala o una tarde tomando tererés en el pasto, estar al lado tuyo siempre es una aventura que elijo una y mil veces.",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/recuerdo-06.jpg",
                FraseIntriga = "Cualquier plan es perfecto..."
            },
            new()
            {
                NumeroDia = 12,
                Titulo = "Vale Gourmet: Cena donde vos no hacés nada 🍝🍷",
                Subtitulo = "Cocinero y lavaplatos incluido",
                Mensaje = "Vale por una cena completa preparada por Fran o encargada de tu lugar favorito. Vos no tocás una olla ni una esponja.",
                Tipo = TipoContenido.Vale,
                EsVale = true,
                TituloVale = "Vale por una Cena Libre de Tareas",
                DescripcionVale = "Fran cocina o pide, sirve, pone la mesa y limpia todo. Candela solo disfruta donde vos quieras.",
                CodigoVale = "VALE-CENA-12",
                IconoVale = "bi-egg-fried",
                FraseIntriga = "Una noche para relajarte..."
            },
            new()
            {
                NumeroDia = 13,
                Titulo = "Tu Eres Chingon Mi Chingon 🦁💪",
                Subtitulo = "Por tu fuerza, tu personalidad y tu corazón",
                Mensaje = "Amo tu apodo porque te define entera: sos fuerte, le ponés amor a todo hasta tus dias dificiles, vas al frente y no te achicás con nada. Admirarte es una de las cosas más fáciles y lindas de mi vida.",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/recuerdo-07.jpg",
                FraseIntriga = "Tu forma de ser..."
            },
            new()
            {
                NumeroDia = 14,
                Titulo = "Risas cómplices 🌟",
                Subtitulo = "Nuestra conexión única",
                Mensaje = "Esos códigos nuestros donde con solo mirarnos ya sabemos de qué nos estamos riendo sin decir una sola palabra.",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/recuerdo-08.jpg",
                FraseIntriga = "Esas miradas que dicen todo..."
            },
            new()
            {
                NumeroDia = 15,
                Titulo = "Videito de Nosotros 🎬🍿",
                Subtitulo = "Un instante guardado para siempre",
                Mensaje = "Mirá este video corto que rescata la esencia pura de lo bien que la pasamos juntos.",
                Tipo = TipoContenido.Video,
                RutaVideo = "/media/videos/video-1.mp4",
                FraseIntriga = "Un instante en movimiento..."
            },
            new()
            {
                NumeroDia = 16,
                Titulo = "Vale Heladito: El bajón perfecto 🍦🍧",
                Subtitulo = "Válido para 1 kilo o cucurucho",
                Mensaje = "Vale canjeable por un helado de tus gustos preferidos en la heladería que elijas donde vos quieras. Para disfrutar tirados viendo una serie.",
                Tipo = TipoContenido.Vale,
                EsVale = true,
                TituloVale = "Vale por un Helado Antojo",
                DescripcionVale = "Válido para un helado rico donde vos quieras.",
                CodigoVale = "VALE-HELADO-16",
                IconoVale = "bi-snow",
                FraseIntriga = "Un dulce permitido..."
            },
            new()
            {
                NumeroDia = 17,
                Titulo = "Tu abrazo es mi lugar seguro 🏡",
                Subtitulo = "Siempre que vuelvo a vos",
                Mensaje = "No hay nada más lindo que verte los findes y poder abrazarte, es como volver a conectar a la tierra.",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/recuerdo-09.jpg",
                FraseIntriga = "Mi cable a tierra..."
            },
            new()
            {
                NumeroDia = 18,
                Titulo = "Espontaneidad pura 📸",
                Subtitulo = "Sin poses, 100% nosotros",
                Mensaje = "Las mejores fotos son las que salen sin planear, las que capturan la risa sincera y el momento exacto.",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/recuerdo-10.jpg",
                FraseIntriga = "Capturados al natural..."
            },
            new()
            {
                NumeroDia = 19,
                Titulo = "Noches de juegos 🎱🃏📱",
                Subtitulo = "Todas las veces que jugamos al pool, las cartas o juegos de celular",
                Mensaje = "Todas las veces que jugamos al pool, las cartas o los juegos de celular y siempre te gané... Aunque hagas puchero o te enojes un ratito, esas noches de risas y competencia sana son de mis momentos favoritos con vos.",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/recuerdo-11.jpg",
                FraseChistosa = "Aceptalo amor, el campeón invicto soy yo 🏆😂",
                FraseIntriga = "Noches de juego y risas..."
            },
            new()
            {
                NumeroDia = 20,
                Titulo = "Video Momento Especial 🎥✨",
                Subtitulo = "Para revivir una y otra vez",
                Mensaje = "Dale play a este recuerdo en video que nos muestra tal cual somos cuando estamos juntos.",
                Tipo = TipoContenido.Video,
                RutaVideo = "/media/videos/video-2.mp4",
                FraseIntriga = "Reviviendo momentos..."
            },
            new()
            {
                NumeroDia = 21,
                Titulo = "¡COMODÍN SUPREMO! 👑✨",
                Subtitulo = "Sin peros, sin excusas ni quejas",
                Mensaje = "Este es el vale más poderoso del calendario. Vale por absolutamente lo que a vos se te ocurra donde vos quieras: una salida, un capricho, un favor o una noche de películas. Fran tiene que acatar sin derecho a réplica.",
                Tipo = TipoContenido.Vale,
                EsVale = true,
                TituloVale = "Vale Comodín Especial",
                DescripcionVale = "Válido para un deseo libre a elección donde vos quieras. Irrevocable.",
                CodigoVale = "COMODIN-CANDELA-21",
                IconoVale = "bi-stars",
                FraseIntriga = "El poder en tus manos..."
            },
            new()
            {
                NumeroDia = 22,
                Titulo = "Mirá todo lo que compartimos ✨",
                Subtitulo = "Desde aquel primer día que me viste",
                Mensaje = "Mirá todo lo que compartimos desde aquel primer día que me viste... Nadie pensaría que estaríamos juntos todavía, y acá estamos, más enamorados que nunca construyendo nuestra historia día a día.",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/recuerdo-12.jpg",
                FraseChistosa = "Y pensar que todo empezó con una mirada tuya 😉",
                FraseIntriga = "Desde aquel primer día..."
            },
            new()
            {
                NumeroDia = 23,
                Titulo = "La previa de la Nochebuena 🎄✨",
                Subtitulo = "Luces, emociones y nosotros",
                Mensaje = "Se acerca Navidad y no puedo evitar pensar en lo feliz que me hace pasar estas fechas de la mano con vos.",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/recuerdo-13.jpg",
                FraseIntriga = "La magia en el aire..."
            },
            new()
            {
                NumeroDia = 24,
                Titulo = "Nochebuena: Nuestra 2da Navidad Juntos 🎄💌",
                Subtitulo = "Carta de amor para esta noche mágica",
                Mensaje = "Mi amor, mi vida: hoy es Nochebuena y ya es la segunda vez que tenemos la bendición de celebrar estas fiestas juntos. Gracias por ser mi compañera incondicional, por tus abrazos cálidos, por tu risa y por hacerme sentir tan amado todos los días. Brindo por nosotros, por lo que fuimos, lo que somos y todo lo maravilloso que nos queda por vivir. Te amo con toda mi alma.",
                Tipo = TipoContenido.Carta,
                EsEspecial = true,
                EtiquetaEspecial = "NOCHEBUENA 🎄",
                RutasFotos = "/media/fotos/recuerdo-14.jpg",
                FraseIntriga = "Noche de paz y amor..."
            },
            new()
            {
                NumeroDia = 25,
                Titulo = "¡FELIZ NAVIDAD MI AMOR! 🎅🎁",
                Subtitulo = "Pasó Papá Noel por casa...",
                Mensaje = "¡Feliz Navidad amor de mi vida! Espero que hayas disfrutado la noche. Pero esto no termina acá: este regalo de hoy lo vas a poder ver en persona en casa... ¡Pasó Papá Noel y te dejó un paquete especial esperándote! Andá a buscarlo que es todo tuyo ❤️🎁",
                Tipo = TipoContenido.Carta,
                EsEspecial = true,
                EtiquetaEspecial = "REGALO REAL EN CASA 🎁",
                FraseChistosa = "Corré a fijarte antes de que me lo quede yo 😉",
                FraseIntriga = "Una sorpresa bajo el árbol..."
            },
            new()
            {
                NumeroDia = 26,
                Titulo = "Resaca navideña y relax 🛋️😴",
                Subtitulo = "Día oficial de descanso juntos",
                Mensaje = "Comidita que sobró, aire acondicionado al palo, una serie y nosotros tirados en la cama. El mejor plan del mundo.",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/recuerdo-15.jpg",
                FraseIntriga = "Modo descanso activado..."
            },
            new()
            {
                NumeroDia = 27,
                Titulo = "Galería de caras serias... o no tanto 🤪",
                Subtitulo = "Haciendo pucheros y risas",
                Mensaje = "¿Te acordás estas fotos? Esa capacidad única que tenemos de pasar de una mirada tierna a una mueca ridícula en un microsegundo.",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/anonuevo-caras-puchero.jpg",
                FraseIntriga = "Nuestra verdadera cara..."
            },
            new()
            {
                NumeroDia = 28,
                Titulo = "Risas que curan todo 😁",
                Subtitulo = "Nuestra terapia favorita",
                Mensaje = "Dicen que el amor verdadero es con quien te podés reír hasta que te duela la panza. Con vos no me canso nunca de reír.",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/anonuevo-caras-risas.jpg",
                FraseIntriga = "Risas compartidas..."
            },
            new()
            {
                NumeroDia = 29,
                Titulo = "Cuenta regresiva para el 2027 ⏳",
                Subtitulo = "Quedan apenas 48 horas",
                Mensaje = "Repasando cada foto de este año no puedo creer lo rápido que se pasó el tiempo cuando uno es feliz.",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/recuerdo-16.jpg",
                FraseIntriga = "Quedan pocas horas..."
            },
            new()
            {
                NumeroDia = 30,
                Titulo = "Lo mejor de nosotros 💫",
                Subtitulo = "Por todo lo que aprendimos juntos",
                Mensaje = "Cada discusión nos enseñó a entendernos mejor y cada abrazo nos recordó por qué nos elegimos todos los días.",
                Tipo = TipoContenido.Foto,
                RutasFotos = "/media/fotos/recuerdo-17.jpg;/media/fotos/recuerdo-18.jpg;/media/fotos/recuerdo-19.jpg",
                FraseIntriga = "Lo que construimos..."
            },
            new()
            {
                NumeroDia = 31,
                Titulo = "¡Chau 2026, Hola 2027 Mi Amor! 🎆🥂",
                Subtitulo = "Nuestro balance del año con todo el amor del mundo",
                Mensaje = "Bueno mi vida, hoy termina el año. Tuvimos varias peleas, discusiones y momentos de puro drama, pero por encima de todo eso tuvimos un amor inmenso. Fue un año donde te aguanté muchísimo... ¡pero sé muy bien que el 2027 va a ser todavía peor! 😂 Y sinceramente, eso es una de las cosas que más amo de vos: tu personalidad, tu intensidad y que seas tan única. Brindo por otro año juntos, mi Chingona hermosa. Te amo para siempre.",
                Tipo = TipoContenido.Galeria,
                EsEspecial = true,
                EtiquetaEspecial = "FIN DE AÑO & NUEVO COMIENZO 🎆",
                RutasFotos = "/media/fotos/anonuevo-fiesta-luces.jpg;/media/fotos/recuerdo-19.jpg;/media/fotos/recuerdo-18.jpg;/media/fotos/recuerdo-17.jpg;/media/fotos/recuerdo-16.jpg;/media/fotos/anonuevo-caras-puchero.jpg;/media/fotos/anonuevo-caras-risas.jpg;/media/fotos/dia-6-fiesta-sombrero.jpg",
                RutaVideo = "/media/videos/video-1.mp4",
                FraseChistosa = "Preparate porque en 2027 te voy a amar todavía más (y soportar también 😉)",
                FraseIntriga = "Cerrando un gran capítulo..."
            }
        };

        // Actualizamos o insertamos cada día (en 2 consultas en lugar de 62)
        var contenidosExistentes = await context.DiasContenido.ToDictionaryAsync(d => d.NumeroDia);
        var estadosExistentes = await context.DiasEstado.Select(e => e.NumeroDia).ToHashSetAsync();

        foreach (var dia in dias)
        {
            if (contenidosExistentes.TryGetValue(dia.NumeroDia, out var existente))
            {
                existente.Titulo = dia.Titulo;
                existente.Subtitulo = dia.Subtitulo;
                existente.Mensaje = dia.Mensaje;
                existente.Tipo = dia.Tipo;
                existente.RutasFotos = dia.RutasFotos;
                existente.RutaVideo = dia.RutaVideo;
                existente.SpotifyUrl = dia.SpotifyUrl;
                existente.EsVale = dia.EsVale;
                existente.TituloVale = dia.TituloVale;
                existente.DescripcionVale = dia.DescripcionVale;
                existente.CodigoVale = dia.CodigoVale;
                existente.IconoVale = dia.IconoVale;
                existente.EsEspecial = dia.EsEspecial;
                existente.EtiquetaEspecial = dia.EtiquetaEspecial;
                existente.FraseChistosa = dia.FraseChistosa;
                existente.FraseIntriga = dia.FraseIntriga;
            }
            else
            {
                await context.DiasContenido.AddAsync(dia);
            }

            if (!estadosExistentes.Contains(dia.NumeroDia))
            {
                await context.DiasEstado.AddAsync(new DiaEstado
                {
                    NumeroDia = dia.NumeroDia,
                    Abierto = false,
                    ValeCanjeado = false
                });
            }
        }

        await context.SaveChangesAsync();
    }
}
