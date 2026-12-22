using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

public static class SlugHelper
{
    public static string GerarSlug(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            throw new ArgumentException("Texto inválido para geração do slug.");

        texto = texto.Trim().ToLowerInvariant();

        // Remove acentos
        var textoNormalizado = texto.Normalize(NormalizationForm.FormD);

        var sb = new StringBuilder();

        foreach (var caractere in textoNormalizado)
        {
            var categoria = CharUnicodeInfo.GetUnicodeCategory(caractere);

            if (categoria != UnicodeCategory.NonSpacingMark)
                sb.Append(caractere);
        }

        texto = sb.ToString().Normalize(NormalizationForm.FormC);

        // Remove caracteres especiais
        texto = Regex.Replace(texto, @"[^a-z0-9\s-]", "");

        // Troca espaços por hífen
        texto = Regex.Replace(texto, @"\s+", "-");

        // Evita hífens duplicados
        texto = Regex.Replace(texto, @"-+", "-");

        return texto.Trim('-');
    }
}