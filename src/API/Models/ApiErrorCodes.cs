namespace API.Models;

/// <summary>
/// Códigos de error estandarizados que consume el frontend.
/// Convención de prefijos:
///   auth_ autenticación | val_ validación | res_ recurso | biz_ negocio | sys_ sistema
///
/// REGLA: al agregar un código nuevo, registrarlo también en <see cref="ApiErrorCodeCatalog"/>
/// para que el endpoint POST /api/v1/Diagnostico/codigos-error lo documente automáticamente.
/// </summary>
public static class ApiErrorCodes
{
    // AUTH
    public const string CredencialesIncorrectas = "auth_credenciales_incorrectas";
    public const string TokenExpiro = "auth_token_expiro";
    public const string TokenInvalido = "auth_token_invalido";
    public const string AccesoDenegado = "auth_acceso_denegado";

    // VALIDATION
    public const string ValidationError = "validation_error";
    public const string RequiredField = "val_required_field";
    public const string InvalidFilter = "val_invalid_filter";
    public const string InvalidPagination = "val_invalid_pagination";
    public const string ImagenRequerida = "val_imagen_requerida";
    public const string ImagenFormato = "val_imagen_formato";
    public const string ImagenTamano = "val_imagen_tamano";
    public const string ImagenMime = "val_imagen_mime";
    public const string ImagenBase64Invalido = "val_imagen_base64_invalido";

    // RESOURCE
    public const string NotFound = "res_not_found";

    // BUSINESS
    public const string Duplicated = "biz_duplicated";
    public const string RuleViolated = "biz_rule_violated";

    // SYSTEM
    public const string OperationFailed = "sys_operation_failed";
    public const string MissingConfiguration = "sys_missing_configuration";
    public const string EmailSendFailed = "sys_email_send_failed";
    public const string RequestCancelled = "sys_request_cancelled";
    public const string InternalError = "sys_internal_error";
}

public sealed record ApiErrorCodeDefinition(string Code, string Meaning);

/// <summary>
/// Catálogo autodocumentado de códigos de error para el equipo de frontend.
/// </summary>
public static class ApiErrorCodeCatalog
{
    public static readonly IReadOnlyList<ApiErrorCodeDefinition> Definitions =
    [
        // AUTH
        new(ApiErrorCodes.CredencialesIncorrectas, "Usuario o clave incorrecta."),
        new(ApiErrorCodes.TokenExpiro, "El token JWT expiró y debe renovarse."),
        new(ApiErrorCodes.TokenInvalido, "Token de seguridad inválido o ausente."),
        new(ApiErrorCodes.AccesoDenegado, "El usuario autenticado no tiene permisos sobre el recurso."),

        // VALIDATION
        new(ApiErrorCodes.ValidationError, "Uno o más campos del request no cumplen las reglas de validación."),
        new(ApiErrorCodes.RequiredField, "Campo obligatorio faltante o vacío."),
        new(ApiErrorCodes.InvalidFilter, "Combinación de filtros inválida o parámetros fuera de rango."),
        new(ApiErrorCodes.InvalidPagination, "Parámetros de paginación inválidos."),
        new(ApiErrorCodes.ImagenRequerida, "Debe enviar la imagen en Base64."),
        new(ApiErrorCodes.ImagenFormato, "Formato de imagen no permitido (solo JPEG, PNG o WEBP)."),
        new(ApiErrorCodes.ImagenTamano, "La imagen excede el tamaño máximo permitido."),
        new(ApiErrorCodes.ImagenMime, "El MIME declarado no coincide con el contenido de la imagen."),
        new(ApiErrorCodes.ImagenBase64Invalido, "El contenido Base64 de la imagen es inválido."),

        // RESOURCE
        new(ApiErrorCodes.NotFound, "El recurso solicitado no existe."),

        // BUSINESS
        new(ApiErrorCodes.Duplicated, "Ya existe un registro con los datos indicados."),
        new(ApiErrorCodes.RuleViolated, "Se violó una regla de negocio."),

        // SYSTEM
        new(ApiErrorCodes.OperationFailed, "No se pudo completar la operación solicitada."),
        new(ApiErrorCodes.MissingConfiguration, "Falta una clave de configuración obligatoria en el servidor."),
        new(ApiErrorCodes.EmailSendFailed, "El proveedor de correo rechazó el envío."),
        new(ApiErrorCodes.RequestCancelled, "La solicitud fue cancelada por el cliente."),
        new(ApiErrorCodes.InternalError, "Error interno del servidor.")
    ];
}
