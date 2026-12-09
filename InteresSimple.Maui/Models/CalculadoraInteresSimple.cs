namespace InteresSimple.Maui.Models
{
    public static class CalculadoraInteresSimple
    {
        public static decimal CalcularInteresDelPeriodo(
            decimal montoInicial, decimal tasaInteres, int duracionAnios)
        {
            return montoInicial * (tasaInteres / 100) * duracionAnios;
        }

        public static decimal CalcularImporteTotalPagado(
            decimal montoInicial, decimal tasaInteres, int duracionAnios)
        {
            return montoInicial + CalcularInteresDelPeriodo(
                montoInicial, tasaInteres, duracionAnios);
        }
    }
}