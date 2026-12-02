using Microsoft.Data.SqlClient;

namespace CapaNegocio
{
    public sealed class RegistroDuplicadoException : Exception
    {
        private RegistroDuplicadoException(string mensaje, SqlException causa)
            : base(mensaje, causa)
        {
        }

        internal static void Ejecutar(Action guardar, string mensaje)
        {
            try
            {
                guardar();
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new RegistroDuplicadoException(mensaje, ex);
            }
        }
    }
}
