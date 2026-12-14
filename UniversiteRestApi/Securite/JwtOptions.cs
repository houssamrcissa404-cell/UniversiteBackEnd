using Microsoft.IdentityModel.Tokens;

namespace UniversiteRestApi.Securite;
public sealed record JwtOptions(string Issuer, string Audience, int Minutes, SymmetricSecurityKey SigningKey);
