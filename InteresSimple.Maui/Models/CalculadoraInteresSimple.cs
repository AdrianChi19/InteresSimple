namespace InteresSimple.Maui.Models
{
    public static class CalculadoraInteresSimple
    {
        public static decimal CalcularInteresDelPeriodo(
            decimal montoInicial, decimal tasaInteres, int duracionAños)
        {
            return montoInicial * (tasaInteres / 100) * duracionAños;
        }

        public static decimal CalcularImporteTotalPagado(
            decimal montoInicial, decimal tasaInteres, int duracionAños)
        {
            return montoInicial + CalcularInteresDelPeriodo(
                montoInicial, tasaInteres, duracionAños);
        }
    }
}