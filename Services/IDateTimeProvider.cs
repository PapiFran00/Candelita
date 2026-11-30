namespace CalendarioCande.Services;

public interface IDateTimeProvider
{
    Task<DateTime> ObtenerHoraArgentinaAsync();
    bool DesbloquearTodosLosDias();
    int ObtenerDiaSimulado();
    TimeSpan TiempoJuntos(DateTime fechaInicio);
}
